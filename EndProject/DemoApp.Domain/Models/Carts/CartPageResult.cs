using DemoApp.Domain.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.Domain.Models.Carts
{
    public class CartPageResult<CartViewModel> : PageResult<CartItemViewModel> 
    {
        public decimal TotalAmount { get; set; }
        public CartPageResult(List<CartItemViewModel> items)
        {
            TotalCount= items.Count;
            TotalAmount = items.Sum(s => s.Quantity * s.PurchasePrice);
            Data = items;
        }
    }
}
