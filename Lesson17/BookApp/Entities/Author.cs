using System; // Nhập thư viện hệ thống, cung cấp các lớp cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.ComponentModel.DataAnnotations.Schema; // Nhập thư viện để sử dụng các thuộc tính liên quan đến schema của bảng (ví dụ: Table, Column)
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text;  // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ bất đồng bộ (async)

namespace BookApp.Entities // Định nghĩa không gian tên cho các entity trong ứng dụng BookApp
{
    [Table("Authors")] // Đánh dấu rằng lớp này tương ứng với bảng 'Authors' trong cơ sở dữ liệu
    public class Author : BaseEntity<Guid> // Lớp Author kế thừa từ BaseEntity với khóa chính kiểu Guid
    {
        [Column(TypeName = "nvarchar(500)")] // Định nghĩa kiểu dữ liệu cho trường 'Name' trong cơ sở dữ liệu là nvarchar với độ dài tối đa 500 ký tự
        public string Name { get; set; } = string.Empty; // Thuộc tính Name của tác giả, mặc định là chuỗi rỗng
        public List<Book> Books { get; set; } = new List<Book>(); // Thuộc tính Books, chứa danh sách các cuốn sách liên quan đến tác giả này, mặc định là danh sách rỗng
    }
}
