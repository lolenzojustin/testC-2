using System; // Nhập thư viện cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)

namespace BookApp.Models.Books // Định nghĩa không gian tên cho các mô hình liên quan đến sách trong ứng dụng
{
    public class BookViewModel // Lớp ViewModel để chứa thông tin sách
    {
        public Guid Id { get; set; } // Thuộc tính Id để lưu trữ khóa chính của cuốn sách
        public string Name { get; set; } // Thuộc tính Name để lưu trữ tên của cuốn sách
        public Guid AuthorId { get; set; } // Thuộc tính AuthorId để lưu trữ khóa chính của tác giả
        public string AuthorName { get; set; } // Thuộc tính AuthorName để lưu trữ tên của tác giả
    }
}

