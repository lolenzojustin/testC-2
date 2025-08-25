using LearEF.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearEF.Services
{
    public class AuthorService
    {
        private readonly DemoDbContext _context; // Khai báo biến _context kiểu DemoDbContext để tương tác với cơ sở dữ liệu
        public AuthorService()
        {
            _context = new DemoDbContext(); // Khi chạy AuthorService sẽ Khởi tạo đối tượng _context để sử dụng các phương thức của DemoDbContext
        }
    }
}
