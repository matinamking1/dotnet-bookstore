
namespace Shop.Presentation.Facade.Geography.Cities.Requests
{
    public sealed record CreateCityRequest(string Name, long StateId)
    {
        public override string ToString() => "CreateCityRequest { [redacted] }";
    }
}
