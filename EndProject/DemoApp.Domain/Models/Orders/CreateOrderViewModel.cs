using DemoApp.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DemoApp.Domain.Models.Orders
{
    public class CreateOrderViewModel
    {
        [Required]
        public string ShippingAddress { get; set; } = string.Empty;
        [Required]
        public PaymentMethod PaymentMethod { get; set; }
    }
}
