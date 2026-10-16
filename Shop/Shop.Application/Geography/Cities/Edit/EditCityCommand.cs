using Common.Application;

namespace Shop.Application.Geography.Cities.Edit
{
    public class EditCityCommand : IBaseCommand
    {
        public long CityId { get; private set; }
        public string Name { get; private set; }
        public long StateId { get; private set; }

        public EditCityCommand(string name, long stateId, long cityId)
        {
            Name = name;
            StateId = stateId;
            CityId = cityId;
        }
    }
}