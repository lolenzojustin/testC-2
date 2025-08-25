using DemoApp.Api.Controllers.Base;
using DemoApp.Domain.Abstractions.ApplicationServices;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Products;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Api.Controllers.Public
{

    public class ProductController : NoAuthorizeController
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpPost]
        [Route("get-products")]
        public async Task<PageResult<ProductListingViewModel>> GetProducts([FromBody] ProductSearchQuery query)
        {
            var result = await _productService.GetProductsForListingPage(query);
            return result;
        }

        [HttpGet]
        [Route("get-product-detail/{productId}")]
        public async Task<ProductDetailViewModel> GetProductDetail(Guid productId)
        {
            var result = await _productService.GetProductForDetailPage(productId);
            return result;
        }
    }
}
