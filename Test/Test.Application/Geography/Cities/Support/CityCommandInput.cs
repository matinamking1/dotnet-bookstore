using Shop.Application.Geography.Cities.Create;
using Shop.Application.Geography.Cities.Edit;

namespace Test.Application.Geography.Cities.Support
{
    internal sealed class CityCommandInput
    {
        public string Name { get; set; } = "Tehran";
        public long StateId { get; set; } = 2;
        public long CityId { get; set; } = 42;
        public CreateCityCommand Create() => new(Name, StateId);
        public EditCityCommand Edit() => new(Name, StateId, CityId);
    }
}