using System; // Nhập thư viện cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)

namespace BookApp.Models.Authors // Định nghĩa không gian tên cho các mô hình liên quan đến tác giả trong ứng dụng BookApp
{
    public class AuthorViewModel // Lớp AuthorViewModel dùng để truyền dữ liệu về tác giả
    {
        public Guid Id { get; set; } // Thuộc tính Id, kiểu dữ liệu Guid, dùng để lưu trữ khóa chính của tác giả
        public string Name { get; set; } // Thuộc tính Name, kiểu chuỗi, lưu tên tác giả

        public List<string> Books { get; set; } // Thuộc tính Books, danh sách các cuốn sách của tác giả, kiểu List<string>
    }
}
