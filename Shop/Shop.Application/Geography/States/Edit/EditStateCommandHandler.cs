using Common.Application;
using Shop.Domain.Geography.States.Repository;

namespace Shop.Application.Geography.States.Edit
{
    public class EditStateCommandHandler : IBaseCommandHandler<EditStateCommand>
    {
        private readonly IStateRepository _stateRepository;

        public EditStateCommandHandler(IStateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }

        public async Task<OperationResult> Handle(EditStateCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var state = await _stateRepository.GetTracking(request.StateId, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            if (state == null)
            {
                return OperationResult.NotFound();
            }

            state.Edit(request.Name);

            cancellationToken.ThrowIfCancellationRequested();

            await _stateRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}