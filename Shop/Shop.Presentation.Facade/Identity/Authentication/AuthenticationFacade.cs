using Common.Application;
using Common.Application.Security;
using Common.Application.Validation;
using MediatR;
using Shop.Application.Customers.Users.Register;
using Shop.Presentation.Facade.Security;

namespace Shop.Presentation.Facade.Identity.Authentication
{
    internal sealed class AuthenticationFacade : IAuthenticationFacade
    {
        private readonly ISender _sender;
        private readonly IAccessSessionService _sessions;
        private readonly ICurrentActor _actor;
        public AuthenticationFacade(ISender sender, IAccessSessionService sessions, ICurrentActor actor)
        {
            _sender = sender;
            _sessions = sessions;
            _actor = actor;
        }
        public Task<OperationResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            if (request.Password == null || request.Password.Length < 12 || request.Password.Length > 30)
                throw new InvalidCommandException("Password must contain 12 to 30 characters.");
            return _sender.Send(new RegisterUserCommand(request.Email, request.Password), cancellationToken);
        }
        public Task<AccessTokens?> LoginAsync(LoginRequest request, CancellationToken cancellationToken) =>
            _sessions.LoginAsync(request.Email, request.Password, cancellationToken);
        public Task<AccessTokens?> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken) =>
            _sessions.RefreshAsync(request.RefreshToken, cancellationToken);
        public Task<bool> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken) =>
            _sessions.ChangePasswordAsync(_actor.RequireUserId(), request.CurrentPassword, request.NewPassword, cancellationToken);
        public Task LogoutAsync(bool allSessions, CancellationToken cancellationToken) =>
            _sessions.RevokeAsync(_actor.RequireUserId(), allSessions ? null : _actor.RequireSessionId(), cancellationToken);
    }
}
