using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnGeneric.Entities
{
    public abstract class BaseEntity <Tkey>
    {
        public Tkey Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedUserId { get; set; }
        public DateTime UpdatedDate { get; set; }
        public Guid UpdatedUserId { get; set; }
    }
}
