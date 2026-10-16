using Common.Application;

namespace Shop.Application.Geography.Cities.Create
{
    public class CreateCityCommand : IBaseCommand
    {
        public string Name { get; private set; }
        public long StateId { get; private set; }

        public CreateCityCommand(string name, long stateId)
        {
            Name = name;
            StateId = stateId;
        }
    }
}