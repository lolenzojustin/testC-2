using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Models.Books
{
    public class CreateBookViewModel // Class này được sử dụng để tạo mới một cuốn sách với tên và ID của tác giả.
    {
        public string Name { get; set; }
        public Guid AuthorId { get; set; }
    }
}
