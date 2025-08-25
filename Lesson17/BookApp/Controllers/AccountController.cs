using BookApp.Models.Accounts;  // Thêm không gian tên chứa các mô hình tài khoản.
using Microsoft.AspNetCore.Identity;  // Thêm không gian tên của ASP.NET Core Identity để sử dụng các lớp liên quan đến xác thực và phân quyền.
using Microsoft.AspNetCore.Mvc;  // Thêm không gian tên của ASP.NET Core MVC để sử dụng các controller và view.
using Microsoft.EntityFrameworkCore;
namespace BookApp.Controllers  // Định nghĩa không gian tên cho controller của ứng dụng.
{
    public class AccountController : Controller  // Khai báo lớp AccountController kế thừa từ lớp Controller của ASP.NET Core MVC.
    {
        private readonly UserManager<IdentityUser> _userManager;  // Khai báo biến _userManager để quản lý người dùng (IdentityUser).
        private readonly RoleManager<IdentityRole> _roleManager;  // Khai báo biến _roleManager để quản lý vai trò người dùng (IdentityRole).
        private readonly SignInManager<IdentityUser> _signInManager;  // Khai báo biến _signInManager để quản lý đăng nhập người dùng.

        public AccountController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<IdentityUser> signInManager)  // Constructor để nhận các dịch vụ vào controller.
        {
            _userManager = userManager;  // Gán giá trị cho _userManager.
            _roleManager = roleManager;  // Gán giá trị cho _roleManager.
            _signInManager = signInManager;  // Gán giá trị cho _signInManager.
        }

        public IActionResult CreateRole() //Phương thức CreateRole này xử lý yêu cầu GET, khi người dùng truy cập trang để tạo vai trò mới.
        {
            return View();  // Trả về View để người dùng có thể nhập tên vai trò mới.
        }

        [HttpPost]  // Phương thức này xử lý yêu cầu POST khi người dùng gửi thông tin vai trò mới.
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(CreateRoleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var role = new IdentityRole();  // Khởi tạo đối tượng IdentityRole mới.
            role.Name = model.RoleName;  // Gán tên vai trò từ model vào đối tượng role.

            var result = await _roleManager.CreateAsync(role);  // Gọi _roleManager để tạo vai trò mới trong cơ sở dữ liệu.

            if (result.Succeeded)  // Kiểm tra nếu việc tạo vai trò thành công.
            {
                return Redirect("/");  // Nếu thành công, chuyển hướng người dùng về trang chủ.
            }
            else  // Nếu tạo vai trò thất bại.
            {
                return RedirectToAction("Error", "Home");  // Chuyển hướng người dùng đến trang Error.
            }
        }
        public async Task<IActionResult> CreateUser()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = roles;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = new IdentityUser
            {
                Email = model.Email,
                UserName = model.UserName
            };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var role = await _roleManager.Roles.FirstOrDefaultAsync(s => s.Id == model.RoleId);
                if (role == null)
                {
                    return RedirectToAction("Error", "Home");
                }

                var addRoleResult = await _userManager.AddToRoleAsync(user, role.Name);
                if (addRoleResult.Succeeded)
                {
                    return Redirect("/");
                }
            }
            return RedirectToAction("Error", "Home");
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, $"user {model.Email} is not found");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                return Redirect("/");
            }

            ModelState.AddModelError(string.Empty, "password is not correct");
            return View(model);
        }
        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}
