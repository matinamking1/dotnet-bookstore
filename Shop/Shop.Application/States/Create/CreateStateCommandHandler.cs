using Common.Application;
using Shop.Domain.StateAgg;
using Shop.Domain.StateAgg.Repository;

namespace Shop.Application.States.Create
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
            var state = new State(request.Name);

            _stateRepository.Add(state);
            await _stateRepository.Save();

            return OperationResult.Success();
        }
    }
}