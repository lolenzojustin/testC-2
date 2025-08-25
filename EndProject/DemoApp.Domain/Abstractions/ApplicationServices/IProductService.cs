using Demo.Application.Products;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Products;
using DemoApp.Domain.Models.Users;

namespace DemoApp.Domain.Abstractions.ApplicationServices
{
    public interface IProductService
    {
        Task<PageResult<ProductListingViewModel>> GetProductsForListingPage(ProductSearchQuery query);
        Task<ProductDetailViewModel> GetProductForDetailPage(Guid id);

        Task<ResponseResult> UpdateStatus(UpdateStatusViewModel model);
        Task<ResponseResult> CreateProduct(CreateProductViewModel model, UserProfileModel currentUser);
        Task<ResponseResult> UpdateProduct(UpdateProductViewModel model, UserProfileModel currentUser);
        Task<ResponseResult> DeleteProduct(Guid productId);
    }
}
