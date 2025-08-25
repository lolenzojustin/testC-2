using System; // Nhập thư viện cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)

namespace BookApp.Models.Authors // Định nghĩa không gian tên cho các mô hình liên quan đến tác giả trong ứng dụng
{
    public class UpdateAuthorViewModel // Lớp ViewModel để cập nhật thông tin tác giả
    {
        public Guid Id { get; set; } // Thuộc tính Id để lưu trữ khóa chính của tác giả, kiểu dữ liệu là Guid
        public string Name { get; set; } // Thuộc tính Name để lưu trữ tên của tác giả
    }
}
