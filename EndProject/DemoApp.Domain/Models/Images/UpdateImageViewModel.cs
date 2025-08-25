using System.ComponentModel.DataAnnotations;

namespace DemoApp.Domain.Models.Images
{
    public class UpdateImageViewModel
    {
        [Required]
        public Guid ImageId { get; set; }

        [Required]
        public string ImageName { get; set; }
    }
}
