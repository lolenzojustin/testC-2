using DemoWeb.Services; // Kết nối với dịch vụ trong DemoWeb
using Microsoft.AspNetCore.Mvc; // Sử dụng thư viện MVC của ASP.NET Core

namespace DemoWeb.Controllers // Định nghĩa namespace của Controller trong ứng dụng
{
    public class DemoController : Controller // DemoController là một lớp điều khiển trong ASP.NET Core MVC, kế thừa từ lớp Controller
    {
        private readonly IServiceA _serviceA1; // Khai báo một biến dịch vụ _serviceA1 kiểu IServiceA
        private readonly IServiceA _serviceA2; // Khai báo một biến dịch vụ _serviceA2 kiểu IServiceA
        public DemoController(IServiceA serviceA1, IServiceA serviceA2) // Constructor nhận 2 tham số dịch vụ IServiceA
        {
            _serviceA1 = serviceA1;  // Gán tham số serviceA1 cho biến _serviceA1
            _serviceA2 = serviceA2; // Gán tham số serviceA2 cho biến _serviceA2
        }
        public IActionResult Index() // Phương thức Action để hiển thị trang chính (Index)
        {

            ViewBag.Id1 = _serviceA1.Id; // Lưu giá trị Id từ serviceA1 vào ViewBag để truy cập trong View
            ViewBag.Id2 = _serviceA2.Id; // Lưu giá trị Id từ serviceA2 vào ViewBag để truy cập trong View
            return View(); // Trả về View để hiển thị
        }

        public IActionResult TestPage() // Phương thức Action để hiển thị một trang test
        {

            return View(); // Trả về View cho trang test
        }
    }
}
