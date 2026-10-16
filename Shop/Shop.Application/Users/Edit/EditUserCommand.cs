using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.Customers.Users.Enums;

namespace Shop.Application.Users.Edit
{
    public record EditUserCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public string Name { get; private set; }
        public string Family { get; private set; }
        public IFormFile AvatarName { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Email { get; private set; }
        public Gender Gender { get; private set; }

        public EditUserCommand(string name, string family, string phoneNumber, string email,
            Gender gender, long userId, IFormFile avatarName)
        {
            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            Gender = gender;
            UserId = userId;
            AvatarName = avatarName;
        }
    }
}