using Shop.Query.Geography.States.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Geography.States.Show
{
    public sealed record GetStateByIdQuery(long Id) : IQuery<StateDto?>;
}