using System.ComponentModel.DataAnnotations;
using DemoApp.Domain.Models.Images;

namespace DemoApp.Domain.Models.Categories
{
    public class UpdateCategoryViewModel
    {
        [Required]
        public string CategoryName { get; set; }

        [Required]
        public Guid CategoryId { get; set; }
        public List<Guid> ImageIds { get; set; }
    }
}
