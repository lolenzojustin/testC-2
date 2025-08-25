using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.Domain.Models.Reviews
{
    public class CreateReviewViewModel
    {
        public string Content { get; set; }
        public int Rating { get; set; }
        public Guid ProductId { get; set; }
    }
}
