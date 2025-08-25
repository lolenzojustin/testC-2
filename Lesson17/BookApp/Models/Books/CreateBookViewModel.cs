using System; // Nhập thư viện cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)

namespace BookApp.Models.Books // Định nghĩa không gian tên cho các mô hình liên quan đến sách trong ứng dụng
{
    public class CreateBookViewModel // Lớp ViewModel dùng để tạo mới cuốn sách
    {
        public string Name { get; set; } // Thuộc tính Name chứa tên của cuốn sách
        public Guid AuthorId { get; set; } // Thuộc tính AuthorId chứa khóa chính của tác giả, kiểu dữ liệu Guid
    }
}
