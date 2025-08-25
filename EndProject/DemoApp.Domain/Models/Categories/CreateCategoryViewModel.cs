using System.ComponentModel.DataAnnotations;
using DemoApp.Domain.Models.Images;

namespace DemoApp.Domain.Models.Categories
{
    public class CreateCategoryViewModel
    {
        [Required]
        public string CategoryName { get; set; }
    }
}
