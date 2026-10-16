using Common.Application;
using Shop.Domain.Geography.States.Repository;

namespace Shop.Application.States.Edit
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
            var state = await _stateRepository.GetTracking(request.StateId);

            if (state == null)
            {
                return OperationResult.NotFound();
            }

            state.Edit(request.Name);

            await _stateRepository.Save();

            return OperationResult.Success();
        }
    }
}