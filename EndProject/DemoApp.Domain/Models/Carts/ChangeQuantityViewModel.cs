using System.ComponentModel.DataAnnotations;

namespace DemoApp.Domain.Models.Carts
{
    public class ChangeQuantityViewModel
    {
        [Required]
        public Guid VariantId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
