using System; // Nhập thư viện cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các lớp Collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)


namespace BookApp.Models // Định nghĩa không gian tên cho các mô hình trong ứng dụng
{
    public class SearchQuery // Lớp dùng để tìm kiếm và phân trang dữ liệu
    {
        public int PageIndex { get; set; } = 1; // Thuộc tính PageIndex để lưu chỉ số trang hiện tại, mặc định là trang 1
        public int PageSize { get; set; } = 10; // Thuộc tính PageSize để lưu số lượng mục trên mỗi trang, mặc định là 10

        public int SkipNo => (PageIndex - 1) * PageSize; // Thuộc tính tính toán số mục cần bỏ qua (skip) trong truy vấn, phục vụ cho phân trang

        public string Keyword { get; set; } = string.Empty; // Thuộc tính Keyword để lưu trữ từ khóa tìm kiếm, mặc định là chuỗi rỗng

    }
}
