using Common.Application;

namespace Shop.Application.Geography.States.Edit
{
    public record EditStateCommand : IBaseCommand
    {
        public long StateId { get; private set; }
        public string Name { get; private set; }

        public EditStateCommand(string name, long stateId)
        {
            Name = name;
            StateId = stateId;
        }
    }
}