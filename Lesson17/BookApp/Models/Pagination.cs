using System; // Nhập thư viện cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)


namespace BookApp.Models // Định nghĩa không gian tên cho các mô hình trong ứng dụng
{
    public class Pagination<T> // Lớp dùng để phân trang dữ liệu, sử dụng kiểu dữ liệu tổng quát T
    {
        public List<T> Data { get; set; } // Thuộc tính Data lưu trữ dữ liệu của trang hiện tại
        public int Total { get; set; } // Thuộc tính Total lưu trữ tổng số mục trong tất cả các trang
    }
}
