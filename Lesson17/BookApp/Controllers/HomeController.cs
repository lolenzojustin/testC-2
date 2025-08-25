using BookApp.Models; // Nh?p các mô hình c?n thi?t trong ?ng d?ng
using Microsoft.AspNetCore.Mvc;  // Nh?p ASP.NET Core MVC ?? t?o Controller và View
using System.Diagnostics; // Nh?p th? vi?n ?? s? d?ng các công c? g? l?i và theo dõi

namespace BookApp.Controllers // ??nh ngh?a không gian tên cho controller
{
    public class HomeController : Controller // L?p HomeController k? th?a t? Controller c?a ASP.NET Core
    {
        private readonly ILogger<HomeController> _logger; // Khai báo logger ?? ghi l?i thông tin g? l?i và log h? th?ng

        public HomeController(ILogger<HomeController> logger) // Constructor nh?n vào m?t logger
        {
            _logger = logger; // Gán logger vào bi?n _logger ?? s? d?ng trong các ph??ng th?c khác
        }

        public IActionResult Index() // Ph??ng th?c Index tr? v? trang ch? (home page)
        {
            return View(); // Tr? v? View cho trang ch?
        }

        public IActionResult Privacy() // Ph??ng th?c Privacy tr? v? trang quy?n riêng t?
        {
            return View(); // Tr? v? View cho trang quy?n riêng t?
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)] // C?u hình ?? không l?u tr? b? nh? cache cho trang l?i
        public IActionResult Error() // Ph??ng th?c Error x? lý trang l?i
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }); // Tr? v? View l?i v?i thông tin RequestId
        }
    }
    
}
