using Shop.Domain.Shared.ValueObject;
using Common.Application;
using FluentValidation;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;

namespace Shop.Application.Catalog.Authors.Create
{
    public class CreateAuthorCommandHandler : IBaseCommandHandler<CreateAuthorCommand, long>
    {
        private readonly IAuthorRepository _authors;
        private readonly IAuthorDomainService _service;
        public CreateAuthorCommandHandler(IAuthorRepository authors, IAuthorDomainService service)
        {
            _authors = authors;
            _service = service;
        }

        public async Task<OperationResult<long>> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var author = new Author(_service, request.Name, new Slug(request.Slug), request.Biography);
            await _authors.AddAsync(author, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _authors.Save(cancellationToken);
            return OperationResult<long>.Success(author.Id);
        }
    }
}
