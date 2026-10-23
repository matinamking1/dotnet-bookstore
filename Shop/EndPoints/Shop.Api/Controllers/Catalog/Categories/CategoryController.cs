using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Catalog.Categories;
using Shop.Presentation.Facade.Catalog.Categories.Requests;

namespace Shop.Api.Controllers.Catalog.Categories
{
    [Route("api/v1")]
    public sealed class CategoryController : ApiControllerBase
    {
        private readonly ICategoryFacade _facade;
        public CategoryController(ICategoryFacade facade) => _facade = facade;

        [HttpPost("categories")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateCategoryAsync(request, cancellationToken), created: true);

        [HttpPost("categories/{id:long}/children")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> CreateChildCategory([FromRoute] long id, [FromBody] CreateChildCategoryRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateChildCategoryAsync(id, request, cancellationToken), created: true);

        [HttpPut("categories/{id:long}")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> EditCategory([FromRoute] long id, [FromBody] EditCategoryRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditCategoryAsync(id, request, cancellationToken), created: false);

        [HttpGet("categories")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 100) =>
            Read(await _facade.GetCategoriesAsync(page, take, cancellationToken));

        [HttpGet("categories/{categoryId:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategoryById(CancellationToken cancellationToken, [FromRoute] long categoryId) =>
            Read(await _facade.GetCategoryByIdAsync(categoryId, cancellationToken));

        [HttpGet("categories/{parentId:long}/children")]
        [AllowAnonymous]
        public async Task<IActionResult> GetChildCategories(CancellationToken cancellationToken, [FromRoute] long parentId, [FromQuery] int page = 1, [FromQuery] int take = 100) =>
            Read(await _facade.GetChildCategoriesAsync(page, take, parentId, cancellationToken));
    }
}
