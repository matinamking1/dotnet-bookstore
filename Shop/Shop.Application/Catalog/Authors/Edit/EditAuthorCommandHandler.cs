using Shop.Domain.Shared.ValueObject;
using Common.Application;
using FluentValidation;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;

namespace Shop.Application.Catalog.Authors.Edit
{
    public class EditAuthorCommandHandler : IBaseCommandHandler<EditAuthorCommand>
    {
        private readonly IAuthorRepository _authors;
        private readonly IAuthorDomainService _service;
        public EditAuthorCommandHandler(IAuthorRepository authors, IAuthorDomainService service)
        {
            _authors = authors;
            _service = service;
        }

        public async Task<OperationResult> Handle(EditAuthorCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var author = await _authors.GetTracking(request.AuthorId, cancellationToken);
            if (author == null) return OperationResult.NotFound();
            cancellationToken.ThrowIfCancellationRequested();
            author.Edit(_service, request.Name, new Slug(request.Slug), request.Biography);
            await _authors.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
