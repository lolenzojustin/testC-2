using DemoApp.Api.Controllers.Base;
using DemoApp.Api.Filters;
using DemoApp.Domain.Abstractions.ApplicationServices;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Products;
using DemoApp.Domain.Utility;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Api.Controllers.Management
{

    public class AdminProductController : AuthorizeController
    {
        private readonly IProductService _productService;
        public AdminProductController(IProductService productService)
        {
            _productService = productService;
        }

        [Permission(CommonConstants.Permissions.ADD_PRODUCT_PERMISSION)]
        
        [HttpPost]
        [Route("create-product")]
        public async Task<ResponseResult> CreateProduct([FromForm] CreateProductViewModel model)
        {
            var result = await _productService.CreateProduct(model, CurrentUser);
            return result;
        }

        [Permission(CommonConstants.Permissions.UPDATE_PRODUCT_PERMISSION)]
        [HttpPut]
        [Route("update-product")]
        public async Task<ResponseResult> UpdateProduct([FromForm] UpdateProductViewModel model)
        {
            var result = await _productService.UpdateProduct(model, CurrentUser);
            return result;
        }

        [Permission(CommonConstants.Permissions.DELETE_PRODUCT_PERMISSION)]
        [HttpDelete]
        [Route("delete-product/{productId}")]
        public async Task<ResponseResult> DeleteProduct(Guid productId)
        {
            var result = await _productService.DeleteProduct(productId);
            return result;
        }

        [Permission(CommonConstants.Permissions.UPDATE_PRODUCT_PERMISSION)]
        [HttpDelete]
        [Route("update-product-status")]
        public async Task<ResponseResult> UpdateStatus([FromBody] UpdateStatusViewModel model)
        {
            var result = await _productService.UpdateStatus(model);
            return result;
        }
    }
}
