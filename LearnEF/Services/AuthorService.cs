using LearEF.Entities;
using LearnEF.Entities;
using LearnEF.Models.Authors;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Services
{
    public class AuthorService // chứa các hàm Xử lý nghiệp vụ và lưu vào CSDL của Author 
    {
        private readonly DemoDbContext _context; //// Khai báo đối tượng _context để kết nối với CSDL
        public AuthorService()
        {
            _context = new DemoDbContext();// khởi tạo đối tượng DemoDbContext để sử dụng cho các thao tác với cơ sở dữ liệu. khi chạy AuthorService
        }
        public void Create(CreateAuthorViewModel model)  // xử lý nghiệp vụ tạo mới author và lưu vào database
        {
            var author = new Author { Name = model.Name, Id = new Guid() }; // tạo mới 1 author với Id = Guid.NewGuid()
            _context.Set<Author>().Add(author); // cấu trúc để tạo ra 1 author trong datebase
            _context.SaveChanges(); // lưu thay đổi vào database
        }

        public void Update(UpdateAuthorViewModel model) // hàm để update author
        {
            // select * from Authors where Id = model.Id
            var author = _context.Set<Author>().FirstOrDefault(s => s.Id == model.Id); // tìm author có Id trùng với model.Id
            if (author == null) // kiểm tra nếu author không tồn tại
            {
                throw new Exception($"The author with id {model.Id} is not found"); // ném lỗi nếu không tìm thấy author
            }
            author.Name = model.Name;  // cập nhật tên của author từ model
            _context.Set<Author>().Update(author); // lưu thay đổi vào database
            _context.SaveChanges();// lưu các thay đổi vào cơ sở dữ liệu
        }

        public void Delete(Guid id)
        {

           
            var author = _context.Set<Author>().FirstOrDefault(s => s.Id == id); // tìm author có Id trùng với id
            if (author == null)
            {
                throw new Exception($"The author with id {id} is not found"); // ném lỗi nếu không tìm thấy author
            }
            _context.Set<Author>().Remove(author); // xóa author khỏi database
            _context.SaveChanges(); // lưu các thay đổi vào cơ sở dữ liệu
        }

        public List<AuthorViewModel> GetAll() //lấy ra list author
        {
            //select * from author
            var authors = _context.Authors.ToList(); // trả ra danh sách author từ database
            var authorViewModels = authors.Select(s => new AuthorViewModel { Name = s.Name, Id = s.Id }).ToList(); // chuyển đổi từ Author sang AuthorViewModel
            return authorViewModels; // trả về danh sách AuthorViewModel

        }
        public List<AuthorViewModel> GetAllAuthorAndBooks()  // Định nghĩa phương thức trả về danh sách AuthorViewModel
        {
            //select * from author
            var authors = _context.Authors.Include(s => s.Books) // Truy vấn dữ liệu từ bảng Authors và bao gồm thông tin sách liên quan
                .Select(a => new AuthorViewModel // Chọn ra một đối tượng AuthorViewModel mới cho mỗi tác giả
                {
                    Id = a.Id, // Gán Id của tác giả
                    Name = a.Name, // Gán tên của tác giả
                    Books = a.Books.Select(b => b.Name).ToList() // Lấy danh sách tên sách của tác giả và chuyển thành danh sách
                });
            return authors.ToList(); // Chuyển đổi kết quả thành danh sách và trả về

        }
    }
}
