using Common.Application.Files;
using Common.Application.Security;
using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Customers.Users.Create;
using Shop.Application.Customers.Users.Register;
using Shop.Application.Customers.Users.Edit;
using Shop.Application.Customers.Users.AddAddress;
using Shop.Application.Customers.Users.EditAddress;
using Shop.Application.Customers.Users.RemoveAddress;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Customers.Users.Support
{
    internal sealed class UserCommandTestContext
    {
        public IUserRepository Users { get; } = Substitute.For<IUserRepository>();
        public IUserDomainService Domain { get; } = Substitute.For<IUserDomainService>();
        public IPasswordHasher Hasher { get; } = Substitute.For<IPasswordHasher>();
        public IFileStorage Files { get; } = Substitute.For<IFileStorage>();
        public IFileContentValidator Content { get; } = Substitute.For<IFileContentValidator>();
        public IUploadedFile Image { get; } = Substitute.For<IUploadedFile>();

        public UserCommandTestContext()
        {
            Hasher.Hash(Arg.Any<string>()).Returns("test-password-hash");
            Content.IsImageAsync(Arg.Any<IUploadedFile>(), Arg.Any<CancellationToken>()).Returns(true);
            Files.SaveAsync(Arg.Any<IUploadedFile>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns("new.jpg");
        }

        public CreateUserCommandHandler CreateHandler() => new(Users, Domain, Hasher);
        public RegisterUserCommandHandler RegisterHandler() => new(Users, Domain, Hasher);
        public EditUserCommandHandler EditHandler() => new(Users, Domain, Files, Content);
        public AddUserAddressCommandHandler AddAddressHandler() => new(Users);
        public EditUserAddressCommandHandler EditAddressHandler() => new(Users);
        public RemoveUserAddressCommandHandler RemoveAddressHandler() => new(Users);
        public CreateUserCommand Create() => new UserCommandInput().Create();
        public RegisterUserCommand Register() => new UserCommandInput().Register();
        public EditUserCommand Edit(bool avatar = false) => new UserCommandInput().Edit(avatar ? Image : null);
        public AddUserAddressCommand AddAddress() => new AddressCommandInput().AddAddress();
        public EditUserAddressCommand EditAddress() => new AddressCommandInput().EditAddress();
        public RemoveUserAddressCommand RemoveAddress() => new AddressCommandInput().RemoveAddress();

        public User ExistingUser(bool addresses = false, bool customAvatar = false)
        {
            var user = new User("Original", "Original family", "09123456789", "original@example.test",
                "stored-test-hash", Gender.None, Domain);
            SetId(user, 42);
            if (customAvatar) user.SetAvatar("old.jpg");
            if (addresses)
            {
                user.AddAddress(new AddressDetails(1, "1234567890", "Original address", "09123456789", "Original",
                    "Family", "1234567891"));
                SetId(user.Addresses[0], 7);
                user.AddAddress(new AddressDetails(2, "1234567890", "Other address", "09123456789", "Other", "Family",
                    "1234567891"));
                SetId(user.Addresses[1], 8);
                user.ActivateAddress(7);
            }

            Users.GetTracking(42, Arg.Any<CancellationToken>()).Returns(user);
            Domain.ClearReceivedCalls();
            return user;
        }

        public static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id)) ??
                           throw new InvalidOperationException("Identity is missing.");
            property.SetValue(entity, id);
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Users);
            services.AddSingleton(Domain);
            services.AddSingleton(Hasher);
            services.AddSingleton(Files);
            services.AddSingleton(Content);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}