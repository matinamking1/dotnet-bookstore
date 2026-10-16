using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Shop.Application.Users.Edit
{
    public class EditUserCommandHandler : IBaseCommandHandler<EditUserCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserDomainService _userDomainService;
        private readonly ILocalFileService _localFileService;

        public EditUserCommandHandler(IUserRepository userRepository, IUserDomainService userDomainService,
            ILocalFileService localFileService)
        {
            _userRepository = userRepository;
            _userDomainService = userDomainService;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetTracking(request.UserId);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            user.Edit(request.Name, request.Family, request.PhoneNumber, request.Email, request.Gender,
                _userDomainService);

            var avatarName = user.AvatarName;
            var oldAvatarName = "";

            if (request.AvatarName != null)
            {
                avatarName =
                    await _localFileService.SaveFileAndGenerateName(request.AvatarName, Directories.UserImages);
                user.SetAvatar(avatarName);
            }

            await _userRepository.Save();

            if (string.IsNullOrWhiteSpace(oldAvatarName))
            {
                _localFileService.DeleteFile(Directories.UserImages, oldAvatarName);
            }

            return OperationResult.Success();
        }
    }
}