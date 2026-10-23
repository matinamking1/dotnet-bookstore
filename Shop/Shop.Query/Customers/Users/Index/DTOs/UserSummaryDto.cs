namespace Shop.Query.Customers.Users.Index.DTOs
{
    public sealed record UserSummaryDto(long Id, string? Name, string? Family, string Email, string? PhoneNumber);
}