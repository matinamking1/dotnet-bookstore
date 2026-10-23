
namespace Shop.Presentation.Facade.Geography.Cities.Requests
{
    public sealed record EditCityRequest(string Name, long StateId)
    {
        public override string ToString() => "EditCityRequest { [redacted] }";
    }
}
