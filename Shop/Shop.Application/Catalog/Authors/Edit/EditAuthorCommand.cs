using Common.Application;
using FluentValidation;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;

namespace Shop.Application.Catalog.Authors.Edit
{
    public record EditAuthorCommand(long AuthorId, string Name, string Slug, string? Biography = null) : IBaseCommand;
}
