using DemoWeb.Models; // Kết nối với các mô hình trong DemoWeb
using DemoWeb.Services; // Kết nối với các dịch vụ trong DemoWeb
using Microsoft.AspNetCore.Mvc; // Sử dụng thư viện MVC của ASP.NET Core
using System.Diagnostics; // Sử dụng thư viện chẩn đoán hệ thống (dành cho hoạt động và lỗi)

namespace DemoWeb.Controllers // Định nghĩa namespace của Controller trong ứng dụng
{
    public class HomeController : Controller // HomeController là một lớp điều khiển trong ASP.NET Core MVC, kế thừa từ lớp Controller
    {
        private readonly ILogger<HomeController> _logger; // Khai báo biến logger kiểu ILogger để ghi lại thông tin nhật ký
        private readonly ServiceA _serviceA1; // Khai báo một biến dịch vụ _serviceA1 kiểu IServiceA
        private readonly ServiceA _serviceA2; // Khai báo một biến dịch vụ _serviceA2 kiểu IServiceA


        public HomeController(ILogger<HomeController> logger) // Constructor nhận logger từ dịch vụ
        {
            _logger = logger; // Gán logger cho biến _logger
            _serviceA1 = new ServiceA(); // Khởi tạo đối tượng dịch vụ _serviceA1
            _serviceA2 = new ServiceA(); // Khởi tạo đối tượng dịch vụ _serviceA2

        }

        public IActionResult Index() // Phương thức Action để hiển thị trang chính (Index)
        {

            ViewBag.Id1 = _serviceA1.Id; // Lưu giá trị Id từ serviceA1 vào ViewBag để truy cập trong View
            ViewBag.Id2 = _serviceA2.Id; // Lưu giá trị Id từ serviceA2 vào ViewBag để truy cập trong View

            return View(); // Trả về View để hiển thị
        }

        public IActionResult Privacy() // Phương thức Action để hiển thị trang privacy
        {
            return View(); // Trả về View cho trang privacy
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)] // Cấu hình cache cho Response (không lưu cache)
        public IActionResult Error() // Phương thức Action để xử lý lỗi
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }); // Trả về view lỗi với thông tin lỗi
        }
    }
}
