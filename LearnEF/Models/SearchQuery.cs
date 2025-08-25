using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Models
{
    public class SearchQuery // Class SearchQuery đại diện cho một truy vấn tìm kiếm với các thông tin phân trang và từ khóa tìm kiếm.
    {
        public int PageIndex { get; set; } = 1; // Chỉ số trang hiện tại, mặc định là 1.
        public int PageSize { get; set; } = 10; // Kích thước trang, số lượng mục trên mỗi trang, mặc định là 10.

        public int SkipNo => (PageIndex - 1) * PageSize; // Số lượng mục cần bỏ qua để bắt đầu lấy dữ liệu từ trang hiện tại. Tính toán dựa trên chỉ số trang và kích thước trang.

        public string Keyword { get; set; } = string.Empty; // Từ khóa tìm kiếm, mặc định là chuỗi rỗng. Dùng để lọc dữ liệu dựa trên từ khóa này trong các truy vấn tìm kiếm.

    }
}
