using DemoApp.Domain.Models.Images;
using Newtonsoft.Json;

namespace DemoApp.Domain.Models.Products
{
    public class ProductListingViewModel
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public decimal? Price { get; set; }
        public int? Rating { get; set; }
        public List<ImageViewModel>? Images { get; set; }

        [JsonIgnore]
        public string ImageJson { get; set; }
        public string CategoryName { get; set; }
    }
}
