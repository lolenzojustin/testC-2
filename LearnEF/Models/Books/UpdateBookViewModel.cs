using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Models.Books
{
    public class UpdateBookViewModel // Class này được sử dụng để cập nhật thông tin của một cuốn sách, bao gồm ID, tên và ID của tác giả.
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid AuthorId { get; set; }
    }
}
