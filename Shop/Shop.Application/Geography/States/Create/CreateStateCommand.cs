using Common.Application;

namespace Shop.Application.Geography.States.Create
{
    public record CreateStateCommand : IBaseCommand
    {
        public string Name { get; private set; }

        public CreateStateCommand(string name)
        {
            Name = name;
        }
    }
}