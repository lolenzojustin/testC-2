using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Models.Books
{
    public class BookViewModel //Class BookViewModel có mục đích đại diện cho dữ liệu liên quan đến một cuốn sách và tác giả của nó.
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; }
    }
}
