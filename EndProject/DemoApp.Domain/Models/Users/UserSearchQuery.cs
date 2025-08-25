using DemoApp.Domain.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.Domain.Models.Users
{
    public class UserSearchQuery : SearchQuery
    {
        public bool IsSystemUser { get; set; }
    }
}
