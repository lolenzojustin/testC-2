using BookApp.Models.Books;  // Dùng để nhập các mô hình dữ liệu liên quan đến sách từ dự án
using BookApp.Services;      // Nhập các dịch vụ liên quan đến xử lý logic nghiệp vụ (dịch vụ quản lý sách và tác giả)
using Microsoft.AspNetCore.Mvc;  // Nhập các lớp của ASP.NET Core MVC, bao gồm Controller và các chức năng của nó

namespace BookApp.Controllers // Định nghĩa không gian tên cho các controller trong ứng dụng
{
    public class BookController : Controller // Định nghĩa một controller tên BookController kế thừa từ Controller
    {
        private readonly IBookService _bookService; // Khai báo trường _bookService để quản lý các chức năng liên quan đến sách
        private readonly IAuthorService _authorService; // Khai báo trường _authorService để quản lý các chức năng liên quan đến tác giả
        public BookController(IAuthorService authorService, IBookService bookService)  // Constructor để nhận vào dịch vụ tác giả và dịch vụ sách
        { 
            _authorService = authorService; // Gán dịch vụ tác giả vào trường _authorService
            _bookService = bookService; // Gán dịch vụ sách vào trường _bookService
        }
        public async Task<IActionResult> Index() // Phương thức Index xử lý yêu cầu khi người dùng truy cập trang danh sách sách
        {
            var books = await _bookService.GetAll(); // Gọi phương thức GetAll() từ _bookService để lấy danh sách sách
            return View(books); // Trả về view với danh sách sách lấy được
        }

        public async Task<IActionResult> Create() // Phương thức này xử lý yêu cầu GET để hiển thị form tạo sách
        {
            var authors = await _authorService.GetAll(); // Gọi dịch vụ _authorService để lấy tất cả tác giả
            return View(authors); // Trả về view với danh sách tác giả để người dùng có thể chọn khi tạo sách
        }

        [HttpPost] // Đánh dấu phương thức này nhận yêu cầu POST từ form
        public async Task<IActionResult> Create(CreateBookViewModel model) // Phương thức này xử lý yêu cầu POST khi người dùng gửi form tạo sách
        {
            await _bookService.Add(model); // Gọi dịch vụ _bookService để thêm sách mới với dữ liệu từ model
            return RedirectToAction("Index"); // Sau khi thêm sách, chuyển hướng người dùng về trang danh sách sách (Index)

        }

        public async Task<IActionResult> Update(Guid id)
        {
            var book = await _bookService.GetById(id);   // Lấy thông tin sách từ dịch vụ theo ID.
            var authors = await _authorService.GetAll(); // Lấy danh sách tác giả từ dịch vụ.

            ViewBag.Authors = authors;                   // Gán danh sách tác giả vào ViewBag để sử dụng trong View.

            var model = new UpdateBookViewModel()        // Khởi tạo một đối tượng UpdateBookViewModel với thông tin sách.
            {
                Id = book.Id,                           // Gán Id sách vào model.
                Name = book.Name,                       // Gán tên sách vào model.
                AuthorId = book.AuthorId                // Gán AuthorId vào model.
            };

            return View(model);                         // Trả về View với model chứa thông tin sách và danh sách tác giả.
        }


        [HttpPost]  // Đánh dấu phương thức này nhận yêu cầu POST từ biểu mẫu (form).
        public async Task<IActionResult> Update(UpdateBookViewModel model)  // Phương thức xử lý yêu cầu POST để cập nhật thông tin sách từ biểu mẫu.
        {
            await _bookService.Update(model);  // Gọi dịch vụ _bookService để cập nhật thông tin sách trong cơ sở dữ liệu với dữ liệu từ model.

            return RedirectToAction("Index");  // Sau khi cập nhật thành công, chuyển hướng người dùng về trang "Index" để xem danh sách sách.
        }
        [HttpPost]  // Đánh dấu phương thức này nhận yêu cầu POST từ biểu mẫu (form).
        public async Task<IActionResult> Delete(Guid id)  // Phương thức nhận vào tham số id và thực hiện xóa cuốn sách.
        {
            await _bookService.Delete(id);  // Gọi dịch vụ _bookService để xóa cuốn sách với id tương ứng.

            return RedirectToAction("Index");  // Sau khi xóa thành công, chuyển hướng người dùng về trang "Index" (danh sách sách).
        }
    }
}
