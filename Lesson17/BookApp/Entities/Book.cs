using System; // Nhập thư viện cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.ComponentModel.DataAnnotations.Schema; // Nhập thư viện để sử dụng các thuộc tính liên quan đến schema của bảng (ví dụ: Table, Column)
using System.Linq;// Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)

namespace BookApp.Entities // Định nghĩa không gian tên cho các entity trong ứng dụng BookApp
{
    [Table("Books")] // Đánh dấu rằng lớp này tương ứng với bảng 'Books' trong cơ sở dữ liệu
    public class Book : BaseEntity<Guid> // Lớp Book kế thừa từ BaseEntity với khóa chính kiểu Guid
    {
        [Column(TypeName = "nvarchar(500)")] // Định nghĩa kiểu dữ liệu cho trường 'Name' trong cơ sở dữ liệu là nvarchar với độ dài tối đa 500 ký tự
        public string Name { get; set; } = string.Empty; // Thuộc tính Name của cuốn sách, mặc định là chuỗi rỗng
        public Guid AuthorId { get; set; } // Thuộc tính AuthorId, khóa ngoại liên kết với bảng Author, kiểu dữ liệu là Guid
        [ForeignKey("AuthorId")] // Đánh dấu AuthorId là khóa ngoại liên kết với bảng Author
        public Author Author { get; set; } // Thuộc tính Author, liên kết với đối tượng Author, đại diện cho tác giả của cuốn sách
    }
}
