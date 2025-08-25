using DemoApp.Domain.Enums;
using DemoApp.Domain.Models.Images;
using DemoApp.Domain.Utility;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace DemoApp.Domain.Models.Categories
{
    public class CategoryViewModel
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
       
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public EntityStatus Status { get; set; }
        public List<ImageViewModel>? Images { get; set; }

        [JsonIgnore]
        public  string ImageJson { get; set; }
    }

    
}
