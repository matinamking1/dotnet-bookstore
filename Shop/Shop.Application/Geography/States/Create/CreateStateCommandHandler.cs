using Common.Application;
using Shop.Domain.Geography.States;
using Shop.Domain.Geography.States.Repository;

namespace Shop.Application.Geography.States.Create
{
    public class CreateStateCommandHandler : IBaseCommandHandler<CreateStateCommand>
    {
        private readonly IStateRepository _stateRepository;

        public CreateStateCommandHandler(IStateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }

        public async Task<OperationResult> Handle(CreateStateCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var state = new State(request.Name);

            _stateRepository.Add(state);
            cancellationToken.ThrowIfCancellationRequested();
            await _stateRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}