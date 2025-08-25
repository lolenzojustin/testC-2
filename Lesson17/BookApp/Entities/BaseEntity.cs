using System; // Nhập thư viện hệ thống cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện sử dụng các collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ bất đồng bộ (async)

namespace BookApp.Entities // Định nghĩa không gian tên cho các entity trong ứng dụng BookApp
{
    public abstract class BaseEntity<TKey> // Lớp trừu tượng BaseEntity với kiểu khóa chính là TKey
    {
        public TKey Id { get; set; } // Thuộc tính Id là khóa chính của entity, kiểu dữ liệu là TKey (có thể là Guid, int, hay các kiểu khác)
    }
}
