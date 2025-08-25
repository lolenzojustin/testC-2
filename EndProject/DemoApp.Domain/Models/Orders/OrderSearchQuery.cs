using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoApp.Domain.Models.Commons;

namespace DemoApp.Domain.Models.Orders
{
    public class OrderSearchQuery : SearchQuery
    {
        public Guid? UserId { get; set; }
    }
}
