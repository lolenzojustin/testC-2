using DemoApp.Api.Controllers.Base;
using DemoApp.Api.Filters;
using DemoApp.Domain.Abstractions.ApplicationServices;
using DemoApp.Domain.Models.Categories;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Utility;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Api.Controllers.Management
{

    public class AdminCategoryController : AuthorizeController
    {
        private readonly ICategoryService _categoryService;
        public AdminCategoryController(ICategoryService CategoryService)
        {
            _categoryService = CategoryService;
        }

        [Permission(CommonConstants.Permissions.ADD_CATEGORY_PERMISSION)]
        [HttpPost]
        [Route("create-category")]
        public async Task<ResponseResult> CreateCategory([FromBody] CreateCategoryViewModel model)
        {
            var result = await _categoryService.CreateCategory(model, CurrentUser);
            return result;
        }

        [Permission(CommonConstants.Permissions.UPDATE_CATEGORY_PERMISSION)]
        [HttpPut]
        [Route("update-category")]
        public async Task<ResponseResult> UpdateCategory([FromBody] UpdateCategoryViewModel model)
        {
            var result = await _categoryService.UpdateCategory(model, CurrentUser);
            return result;
        }

        [Permission(CommonConstants.Permissions.DELETE_CATEGORY_PERMISSION)]
        [HttpDelete]
        [Route("delete-category/{categoryId}")]
        public async Task<ResponseResult> DeleteCategory(Guid categoryId)
        {
            var result = await _categoryService.DeleteCategory(categoryId);
            return result;
        }

        [Permission(CommonConstants.Permissions.UPDATE_CATEGORY_PERMISSION)]
        [HttpDelete]
        [Route("update-category-status")]
        public async Task<ResponseResult> UpdateStatus([FromBody] UpdateStatusViewModel model)
        {
            var result = await _categoryService.UpdateStatus(model);
            return result;
        }
    }
}
