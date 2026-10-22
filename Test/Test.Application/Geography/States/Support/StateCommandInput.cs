using Shop.Application.Geography.States.Create;
using Shop.Application.Geography.States.Edit;

namespace Test.Application.Geography.States.Support
{
    internal sealed class StateCommandInput
    {
        public string Name { get; set; } = "Tehran";
        public long StateId { get; set; } = 42;
        public CreateStateCommand Create() => new(Name);
        public EditStateCommand Edit() => new(Name, StateId);
    }
}