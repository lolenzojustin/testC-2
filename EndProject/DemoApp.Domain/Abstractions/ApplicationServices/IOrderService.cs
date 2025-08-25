using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Orders;
using DemoApp.Domain.Models.Users;

namespace DemoApp.Domain.Abstractions.ApplicationServices
{
    public interface IOrderService
    {
        Task<ResponseResult> PlaceOrder(CreateOrderViewModel model, UserProfileModel currentUser);

        Task<ResponseResult> UpdateOrderStatus(UpdateOrderStatusViewModel model);

        Task<PageResult<OrderViewModel>> GetOrders(OrderSearchQuery query);
    }
}
