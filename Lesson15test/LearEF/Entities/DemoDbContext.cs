using LearEF.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearEF.Entities
{
    // DemoDbContext là lớp đại diện cho ngữ cảnh của cơ sở dữ liệu, kế thừa từ DbContext của Entity Framework Core
    // Dùng emtity Framework Core để quản lý các thực thể trong cơ sở dữ liệu
    // DbContext là lớp cơ sở để làm việc với cơ sở dữ liệu trong Entity Framework Core 
    //DemoDbContext dùng để quản lý các thực thể trong cơ sở dữ liệu, bao gồm Author và Book
    // Cần class để khi tạo đối tượng mới kết nối đc vào bảng Book và Author

    // Class này để code c# tương tác với cơ sở dữ liệu
    public class DemoDbContext : DbContext
    {
        public DbSet<Author> Authors { get; set; } // DbSet<Author> là tập hợp các thực thể Author trong cơ sở dữ liệu, tương ứng với bảng Authors
        public DbSet<Book> Books { get; set; } // DbSet<Book> là tập hợp các thực thể Book trong cơ sở dữ liệu, tương ứng với bảng Books

        // Phương thức để kết nối đến cơ sở dữ liệu

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-DQ6TUND\\KTEAM;Database=BookAppTest;User Id=KTEAM;Password=Tunhodenl0n;MultipleActiveResultSets=True;TrustServerCertificate=True;");
        }
    }
}




