using LearEF.Entities;
using LearnEF.Entities;
using LearnEF.Models;
using LearnEF.Models.Books;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Services
{
    
    public class BookService // chứa các hàm Xử lý nghiệp vụ và lưu vào CSDL của Book
    {
        private readonly DemoDbContext _context; // Khai báo đối tượng _context để kết nối với CSDL
        public BookService() // Hàm khởi tạo của BookService, sẽ được gọi khi tạo một đối tượng BookService mới
        {
            _context = new DemoDbContext(); // khởi tạo đối tượng DemoDbContext để sử dụng cho các thao tác với cơ sở dữ liệu.
        }

        public void Add(CreateBookViewModel model) // Nhận đối tượng model chứa thông tin sách mới
        {
            var book = new Book(); // Tạo đối tượng Book mới
            book.AuthorId = model.AuthorId; // Gán AuthorId từ model vào book
            book.Name = model.Name; // Gán Name từ model vào book
            book.Id = new Guid(); // Tạo GUID mới cho Id của book
            _context.Add(book);// Thêm book vào context (đánh dấu là chưa lưu vào DB)
            _context.SaveChanges(); // Lưu các thay đổi vào cơ sở dữ liệu, thực hiện INSERT INTO trong SQL.
        }

        public List<BookViewModel> GetAll()  // Phương thức GetAll trả về danh sách BookViewModel.
        {
            //select * from book as b inner join author as a on ... 
            var books = _context.Books.Include(s => s.Author) // Sử dụng Include để lấy thông tin về tác giả (Author) liên quan đến sách (Book).
                        .Select(b => new BookViewModel
                        // Truy vấn dữ liệu từ bảng Books, đồng thời lấy thông tin về tác giả (Author) liên quan.
                        // `Include(s => s.Author)` tương đương với việc thực hiện INNER JOIN giữa bảng Books và bảng Author.
                        {
                            Id = b.Id, // Gán Id từ bảng Books vào thuộc tính Id của đối tượng BookViewModel.
                            Name = b.Name, // Gán tên sách từ bảng Books vào thuộc tính Name của đối tượng BookViewModel.
                            AuthorId = b.AuthorId,// Gán AuthorId từ bảng Books vào thuộc tính AuthorId của đối tượng BookViewModel.
                            AuthorName = b.Author.Name // Lấy tên tác giả từ bảng Author và gán vào thuộc tính AuthorName của đối tượng BookViewModel.
                        });
            var result = books.ToList(); // Thực thi truy vấn và chuyển kết quả thành một danh sách các đối tượng BookViewModel.
            return result; // Trả về danh sách BookViewModel chứa thông tin sách và tác giả.
        }

        public List<BookViewModel> GetAll1() // Phương thức trả về danh sách BookViewModel
        {
            var books = _context.Books; // Lấy danh sách sách từ cơ sở dữ liệu
            var authors = _context.Authors; // Lấy danh sách tác giả từ cơ sở dữ liệu
            //select * from book as b inner join author as a on ...
            // Câu lệnh LINQ để kết hợp dữ liệu từ bảng sách và bảng tác giả
            var bookViewModels = from b in books
                                 join a in authors // Kết nối bảng sách và tác giả
                                 on b.AuthorId equals a.Id // So sánh AuthorId của sách với Id của tác giả
                                 select new BookViewModel // Tạo đối tượng BookViewModel mới với các thuộc tính
                                 {
                                     Id = b.Id, // Lấy Id của sách
                                     Name = b.Name, // Lấy tên sách
                                     AuthorId = b.AuthorId, // Lấy AuthorId của sách
                                     AuthorName = a.Name // Lấy tên tác giả
                                 };
            var result = bookViewModels.ToList(); // Chuyển kết quả sang danh sách
            return result; // Trả về danh sách các BookViewModel

        }
        public Pagination<BookViewModel> GetPagination(BookSearchQuery query) // Phương thức trả về phân trang của danh sách sách
        {
            var page = new Pagination<BookViewModel>(); // Khởi tạo đối tượng phân trang
            var books = _context.Books.Include(s => s.Author) // Lấy danh sách sách từ cơ sở dữ liệu và bao gồm thông tin tác giả
                        .Select(b => new BookViewModel // Chuyển dữ liệu từ sách sang dạng BookViewModel
                        {
                            Id = b.Id, // Gán Id sách
                            Name = b.Name, // Gán tên sách
                            AuthorId = b.AuthorId, // Gán Id tác giả
                            AuthorName = b.Author.Name // Gán tên tác giả
                        });
            if (!string.IsNullOrEmpty(query.Keyword)) // Nếu từ khóa tìm kiếm không rỗng
            {
                books = books.Where(s => s.Name.Equals(query.Keyword) // Lọc sách theo tên sách
                || s.AuthorName.Equals(query.Keyword)); // Lọc sách theo tên tác giả
            }

            if (query.AuthorId.HasValue) // Nếu có Id tác giả
            {
                books = books.Where(s => s.AuthorId == query.AuthorId.Value); // Lọc sách theo tác giả
            }

            page.Total = books.Count(); // Tính tổng số sách
            page.Data = books.Skip(query.SkipNo) // Bỏ qua số lượng sách theo trang (Skip)
                .Take(query.PageSize) // Lấy số lượng sách theo kích thước trang (PageSize)
                .ToList(); // Chuyển đổi kết quả sang danh sách
            return page;// Trả về kết quả phân trang
        }
    }
}
