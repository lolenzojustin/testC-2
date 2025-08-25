using System;
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)

namespace BookApp.Models.Books // Định nghĩa không gian tên cho các mô hình liên quan đến sách trong ứng dụng
{
    public class BookSearchQuery : SearchQuery // Lớp BookSearchQuery kế thừa từ lớp SearchQuery
    {
        public Guid? AuthorId { get; set; } // Thuộc tính AuthorId để lưu trữ khóa chính của tác giả, kiểu dữ liệu Guid? (nullable Guid)
    } 
}
