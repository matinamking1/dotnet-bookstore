using Common.Query;
using Shop.Query.Catalog.Authors.Show.DTOs;

namespace Shop.Query.Catalog.Authors.Show
{
    public record GetAuthorByIdQuery(long AuthorId) : IQuery<AuthorDetailsDto?>;
}