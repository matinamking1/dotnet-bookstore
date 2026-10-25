using Shop.Infrastructure.Security.Tokens;
using System.Threading.RateLimiting;
using System.Net;
using Microsoft.AspNetCore.HttpOverrides;
using System.Text.Json.Serialization;
using Common.Application.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Shop.Api.Security;
using Shop.Api.Shared;
using Shop.Application.Sales.Orders.ConfirmPayment.Services;
using Shop.Config;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure.Files;
using Shop.Presentation.Facade.Security;
using Shop.Query.Security;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 12 * 1024 * 1024;
    options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(15);
});
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 12 * 1024 * 1024;
    options.ValueLengthLimit = 64 * 1024;
    options.ValueCountLimit = 256;
});
builder.Services.AddControllers().AddControllersAsServices().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.MaxDepth = 16;
    options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHostedService<ExpiredSessionCleanup>();
builder.Services.AddScoped<CurrentActor>();
builder.Services.AddScoped<ICurrentActor>(provider => provider.GetRequiredService<CurrentActor>());
builder.Services.AddScoped<IQueryIdentity>(provider => provider.GetRequiredService<CurrentActor>());
builder.Services.AddAuthentication(BearerSessionHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, BearerSessionHandler>(BearerSessionHandler.SchemeName, _ => { });
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    foreach (var permission in Enum.GetValues<Permission>())
        options.AddPolicy(permission.ToString(), policy => policy.RequireAuthenticatedUser()
            .RequireClaim("permission", ((int)permission).ToString(System.Globalization.CultureInfo.InvariantCulture)));
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ =>
            new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.AddPolicy("authentication", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ =>
            new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(10), QueueLimit = 0 }));
    options.AddPolicy("uploads", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ =>
            new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromHours(1), QueueLimit = 0 }));
});
builder.Services.AddRequestTimeouts(options => options.DefaultPolicy = new RequestTimeoutPolicy
    { Timeout = TimeSpan.FromSeconds(30), TimeoutStatusCode = 504 });
var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
if (origins.Any(origin => !Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
                          uri.UserInfo.Length != 0 || origin != uri.GetLeftPart(UriPartial.Authority)))
    throw new InvalidOperationException("CORS origins must be explicit HTTPS origins.");
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
{
    if (origins.Length > 0)
        policy.WithOrigins(origins).WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
            .WithHeaders("Authorization", "Content-Type");
}));
var trustedProxies = builder.Configuration.GetSection("ReverseProxy:KnownProxies").Get<string[]>() ??
                     Array.Empty<string>();
if (trustedProxies.Any(value => !IPAddress.TryParse(value, out _)))
    throw new InvalidOperationException("Reverse proxy addresses must be explicit IP addresses.");
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    options.KnownProxies.Clear();
    options.KnownIPNetworks.Clear();
    foreach (var address in trustedProxies) options.KnownProxies.Add(IPAddress.Parse(address));
});
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");
var shippingCost = builder.Configuration.GetValue<decimal?>("Checkout:PerSellerShippingCost")
                   ?? throw new InvalidOperationException("Checkout:PerSellerShippingCost (IRR) is required.");
var reservationMinutes = builder.Configuration.GetValue<int?>("Checkout:ReservationMinutes") ?? 15;
builder.Services.RegisterShopDependency(connectionString,
    new CheckoutPolicy(new ShippingMethod("Post", shippingCost), TimeSpan.FromMinutes(reservationMinutes)),
    LocalFileStorageOptions.ForWebRoot(builder.Environment.ContentRootPath));
builder.Services.AddScoped<IOrderPaymentVerifier, UnconfiguredPaymentVerifier>();

var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer is required.");
var jwtAudience = builder.Configuration["Jwt:Audience"] ??
                  throw new InvalidOperationException("Jwt:Audience is required.");
var jwtPrivateKey = builder.Configuration["Jwt:PrivateKeyPem"] ??
                    throw new InvalidOperationException("Jwt:PrivateKeyPem is required in the secret store.");
builder.Services.AddSingleton(new JwtAccessTokenOptions(jwtIssuer, jwtAudience, jwtPrivateKey));

var app = builder.Build();
// Validate the signing key during startup, before accepting requests.
_ = app.Services.GetRequiredService<IAccessTokenService>();
if (trustedProxies.Length > 0) app.UseForwardedHeaders();
app.UseExceptionHandler();
if (!app.Environment.IsDevelopment()) app.UseHsts();
app.Use(async (context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    //context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
    var isSwaggerUi = app.Environment.IsDevelopment()
                      && context.Request.Path.StartsWithSegments("/swagger");

    context.Response.Headers["Content-Security-Policy"] = isSwaggerUi
        ? "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; font-src 'self' data:; connect-src 'self'; frame-ancestors 'none'"
        : "default-src 'none'; frame-ancestors 'none'";
    context.Response.Headers.CacheControl = "no-store";
    if (!context.Request.IsHttps)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsJsonAsync(new { error = "HTTPS is required." });
        return;
    }

    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseCors();
app.UseRequestTimeouts();
app.UseRateLimiter();
var imageRoot = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "images");
Directory.CreateDirectory(imageRoot);
var imageTypes = new FileExtensionContentTypeProvider(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    [".jpg"] = "image/jpeg",
    [".jpeg"] = "image/jpeg",
    [".png"] = "image/png",
    [".gif"] = "image/gif",
    [".webp"] = "image/webp",
    [".bmp"] = "image/bmp"
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imageRoot),
    RequestPath = "/images",
    ContentTypeProvider = imageTypes,
    ServeUnknownFileTypes = false
});
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment()) app.MapOpenApi().RequireAuthorization("ManageRoles");
app.MapControllers();
app.Run();

public partial class Program
{
}