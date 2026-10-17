using Common.Application;
using FluentValidation;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;

namespace Shop.Application.Catalog.Authors.Create
{
    public record CreateAuthorCommand(string Name, string Slug, string? Biography = null) : IBaseCommand<long>;
}
