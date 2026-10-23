using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Application.Catalog.Books.Services
{
    internal sealed class BookDomainService : IBookDomainService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ICategoryRepository _categoryRepository;

        public BookDomainService(IBookRepository bookRepository, ICategoryRepository categoryRepository)
        {
            _bookRepository = bookRepository;
            _categoryRepository = categoryRepository;
        }

        public bool SlugIsExist(Slug slug)
        {
            return _bookRepository.Exists(book => book.Slug == slug);
        }

        public bool CategoryHierarchyIsValid(long root, long child, long leaf)
        {
            return _categoryRepository.Exists(category => category.Id == root && category.ParentId == null)
                   && _categoryRepository.Exists(category => category.Id == child && category.ParentId == root)
                   && _categoryRepository.Exists(category => category.Id == leaf && category.ParentId == child);
        }
    }
}