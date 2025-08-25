using System.ComponentModel.DataAnnotations;
using DemoApp.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using DemoApp.Domain.Models.Images;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DemoApp.Domain.Models.Products
{
    public class CreateProductViewModel
    {
        public string ProductName { get; set; }
        public string? Detail { get; set; }
        public string? Description { get; set; }
        public List<Guid> ImageIds { get; set; }
    }
}
