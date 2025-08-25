using Demo.Application.Services;
using DemoApp.Api.Controllers.Base;
using DemoApp.Domain.Abstractions.ApplicationServices;
using DemoApp.Domain.Models.Categories;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Products;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Api.Controllers.Public
{

    public class CategoryController : NoAuthorizeController
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;
        public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }


        [HttpPost]
        [Route("get-categories")]
        public async Task<PageResult<CategoryViewModel>> GetCategories([FromBody] CategorySearchQuery query)
        {
            _logger.LogError("T3h error");
            var result = await _categoryService.GetCategories(query);
            return result;
        }

        [HttpGet]
        [Route("get-category/{categoryId}")]
        public async Task<CategoryViewModel> GetCategoryById(Guid categoryId)
        {
            var result = await _categoryService.GetCategoryById(categoryId);
            return result;
        }

    }
}
