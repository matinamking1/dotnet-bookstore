using Shop.Domain.Geography.States;

namespace Test.Domain.Domain.Geography.States.Builder
{
    internal sealed class StateBuilder
    {
        private string _name = "Test State";

        public StateBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public State Build()
        {
            return new State(_name);
        }
    }
}