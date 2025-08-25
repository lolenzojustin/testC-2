using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoApp.Domain.Enums;

namespace DemoApp.Domain.Models.Orders
{
    public class UpdateOrderStatusViewModel
    {
        public OrderStatus OrderStatus { get; set; }
        public Guid OrderId { get; set; }
    }
}
