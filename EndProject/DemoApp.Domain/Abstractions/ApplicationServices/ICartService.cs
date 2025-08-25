using DemoApp.Domain.Models.Carts;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Users;

namespace DemoApp.Domain.Abstractions.ApplicationServices
{
    public interface ICartService
    {
        Task<CartPageResult<CartItemViewModel>> GetCart(UserProfileModel currentUser);
        Task<ResponseResult> AddItemToCart(Guid variantId, UserProfileModel currentUser);
        Task<ResponseResult> RemoveItemInCart(Guid variantId, UserProfileModel currentUser);
        Task<ResponseResult> ChangeQuantity(ChangeQuantityViewModel model, UserProfileModel currentUser);
        Task<ResponseResult> ClearCart(UserProfileModel currentUser);
    }
}
