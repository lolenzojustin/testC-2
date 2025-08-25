using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Models.Books
{
    public class BookSearchQuery : SearchQuery // Class này được sử dụng để tìm kiếm sách theo tác giả.
    {
        public Guid? AuthorId { get; set; } // Id của tác giả, kiểu dữ liệu là Guid? (có thể null).
    }
}
