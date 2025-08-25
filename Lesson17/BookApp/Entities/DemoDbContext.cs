using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore; // Nhập thư viện Entity Framework Core, cho phép tương tác với cơ sở dữ liệu
using System; // Nhập thư viện cơ bản của .NET
using System.Collections.Generic; // Nhập thư viện để sử dụng các collection như List, Dictionary
using System.Linq; // Nhập thư viện Linq để thực hiện các truy vấn dữ liệu
using System.Text; // Nhập thư viện xử lý chuỗi (String)
using System.Threading.Tasks; // Nhập thư viện hỗ trợ các tác vụ bất đồng bộ (async)

namespace BookApp.Entities // Định nghĩa không gian tên cho các entity trong ứng dụng BookApp
{
    public class DemoDbContext : IdentityDbContext                                                                                           // Lớp DemoDbContext kế thừa từ DbContext của Entity Framework
    {
        public DbSet<Author> Authors { get; set; } // Định nghĩa DbSet cho bảng Authors
        public DbSet<Book> Books { get; set; } // Định nghĩa DbSet cho bảng Books

        public DemoDbContext(DbContextOptions<DemoDbContext> options) : base(options) // Constructor nhận vào DbContextOptions
        {

        }
    }
}


