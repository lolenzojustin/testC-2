using DemoApp.Api.Controllers.Base;
using DemoApp.Api.Filters;
using DemoApp.Domain.Abstractions.ApplicationServices;
using DemoApp.Domain.Entities;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Orders;
using DemoApp.Domain.Utility;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Api.Controllers.Management
{

    public class AdminOrderController : AuthorizeController
    {
        private readonly IOrderService _orderService;
        public AdminOrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Permission(CommonConstants.Permissions.VIEW_ORDER_PERMISSION)]
        [HttpPost]
        [Route("get-orders")]
        public async Task<PageResult<OrderViewModel>> GetOrder([FromBody] OrderSearchQuery query)
        {
            var result = await _orderService.GetOrders(query);
            return result;
        }

        [Permission(CommonConstants.Permissions.VIEW_ORDER_PERMISSION)]
        [HttpPost]
        [Route("update-order-status")]
        public async Task<ResponseResult> UpdateOrderStatus([FromBody] UpdateOrderStatusViewModel model)
        {
            var result = await _orderService.UpdateOrderStatus(model);
            return result;
        }
    }
}
