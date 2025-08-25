using BookApp.Models.Authors; // Nhập khẩu các mô hình liên quan đến tác giả trong ứng dụng
using BookApp.Services; // Nhập khẩu các dịch vụ xử lý logic liên quan đến tác giả
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc; // Nhập khẩu ASP.NET Core MVC framework để tạo Controller và View
// Dependency Injection (DI) là một kỹ thuật trong lập trình, đặc biệt là trong các ứng dụng hướng đối tượng, giúp tách biệt sự phụ thuộc giữa các lớp. Khi sử dụng DI, thay vì một lớp tự tạo ra đối tượng phụ thuộc của nó, các đối tượng phụ thuộc này sẽ được truyền vào từ bên ngoài. Điều này giúp mã dễ bảo trì hơn, dễ kiểm thử và tăng tính linh hoạt của ứng dụng.
//Dependency Injection được sử dụng trong AuthorController. Cụ thể, đối tượng _authorService được cung cấp cho AuthorController qua constructor (hàm khởi tạo) của lớp. Điều này có nghĩa là AuthorController không phải tự tạo ra đối tượng IAuthorService, mà nó sẽ được tạo ra và truyền vào từ bên ngoài thông qua DI container của ASP.NET Core.
namespace BookApp.Controllers // Tạo namespace cho Controller của ứng dụng BookApp, nơi quản lý các tác giả
{
    [Authorize]
    public class AuthorController : Controller // Tạo lớp AuthorController kế thừa từ Controller, quản lý các hành động liên quan đến tác giả
    {
        private readonly IAuthorService _authorService;     // Khai báo dịch vụ IAuthorService để xử lý các tác vụ liên quan đến tác giả
        public AuthorController(IAuthorService authorService) // Khởi tạo AuthorController với IAuthorService thông qua Dependency Injection
        {
            _authorService = authorService; // Gán dịch vụ IAuthorService vào biến _authorService
        }
        public async Task<IActionResult> Index()    // Phương thức Index để hiển thị danh sách các tác giả
        {
            var authors = await _authorService.GetAllAuthorAndBooks(); // Gọi phương thức GetAllAuthorAndBooks từ _authorService để lấy dữ liệu
            return View(authors);         // Trả về View với dữ liệu authors
        }

        //[Authorize] //để Authorize yêu cầu người dùng phải đăng nhập để truy cập phương thức này. Còn tạo mà không đăng nhập thì ko tạo được
        public IActionResult Create() // Phương thức này trả về trang tạo mới tác giả
        {
            return View(); // Trả về View để người dùng có thể nhập thông tin tác giả mới

        }

        [HttpPost] // Chỉ định phương thức này sẽ được gọi khi gửi form (POST) còn get là gửi ngày trên URL
        public async Task<IActionResult>  Create(CreateAuthorViewModel model) // Phương thức này xử lý việc tạo tác giả sau khi người dùng gửi form
        {
            await _authorService.Create(model); // Gọi phương thức Create từ dịch vụ _authorService để lưu tác giả mớ
            return RedirectToAction("Index"); // Sau khi tạo thành công, chuyển hướng về trang Index để hiển thị danh sách
        }

        public async Task<IActionResult>Update(Guid id) // Phương thức này dùng để hiển thị form chỉnh sửa tác giả
        {
            var author = await _authorService.GetById(id); // Lấy thông tin tác giả từ dịch vụ dựa trên id
            var model = new UpdateAuthorViewModel() // Tạo model để hiển thị thông tin tác giả trong form
            {
                Id = author.Id, // Gán id tác giả vào model
                Name = author.Name, // Gán tên tác giả vào model

            };
            return View(model); // Trả về View với model đã chứa dữ liệu của tác giả
        }

        [HttpPost] // Đánh dấu phương thức này chỉ nhận các yêu cầu POST, tức là khi người dùng gửi form
        public async Task<IActionResult> Update(UpdateAuthorViewModel model) // Phương thức này xử lý yêu cầu POST để cập nhật thông tin tác giả
        {
            await _authorService.Update(model); // Gọi dịch vụ _authorService để cập nhật tác giả với dữ liệu mới từ model
            return RedirectToAction("Index"); // Sau khi cập nhật xong, chuyển hướng người dùng về trang danh sách tác giả
        }
        [HttpPost]  // Đánh dấu phương thức này chỉ nhận các yêu cầu POST, tức là khi người dùng gửi form
        public async Task<IActionResult> Delete(Guid id)  // Phương thức này nhận một tham số id và thực hiện xóa tác giả có id đó
        {
            await _authorService.Delete(id);  // Gọi dịch vụ _authorService để xóa tác giả với id được cung cấp
            return RedirectToAction("Index");  // Sau khi xóa xong, chuyển hướng người dùng về trang danh sách tác giả
        }
    }
}
