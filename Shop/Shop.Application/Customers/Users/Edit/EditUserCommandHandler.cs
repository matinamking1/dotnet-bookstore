using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Shop.Application.Customers.Users.Edit
{
    public class EditUserCommandHandler : IBaseCommandHandler<EditUserCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserDomainService _userDomainService;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public EditUserCommandHandler(IUserRepository userRepository, IUserDomainService userDomainService,
            IFileStorage fileStorage, IFileContentValidator fileContentValidator)
        {
            _userRepository = userRepository;
            _userDomainService = userDomainService;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var user = await _userRepository.GetTracking(request.UserId, cancellationToken);
            if (user == null) return OperationResult.NotFound();
            cancellationToken.ThrowIfCancellationRequested();
            async Task Persist(string? avatarName)
            {
                cancellationToken.ThrowIfCancellationRequested();
                user.Edit(request.Name, request.Family, request.PhoneNumber, request.Email, request.Gender,
                    _userDomainService);
                if (avatarName != null) user.SetAvatar(avatarName);
                cancellationToken.ThrowIfCancellationRequested();
                await _userRepository.Save(cancellationToken);
            }

            if (request.AvatarName == null) await Persist(null);
            else
            {
                var oldAvatar = user.AvatarName == "avatar.png" ? null : user.AvatarName;
                await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.AvatarName,
                    StorageAreas.Avatars, Persist, oldAvatar, cancellationToken);
            }

            return OperationResult.Success();
        }
    }
}