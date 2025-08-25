//Trong C#, để kế thừa và tùy chỉnh ASP.NET Core Identity Framework, bạn cần thực hiện các bước sau để xây dựng hệ thống đăng nhập, quản lý người dùng, phân quyền... theo cách của riêng bạn.

//Bước 1: Cài đặt các gói NuGet cần thiết
//dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
//dotnet add package Microsoft.EntityFrameworkCore.SqlServer
//dotnet add package Microsoft.EntityFrameworkCore.Tools
//Bước 2: Tạo lớp người dùng kế thừa từ IdentityUser
//using Microsoft.AspNetCore.Identity;

//public class ApplicationUser : IdentityUser
//{
//    public string FullName { get; set; }
//    public DateTime DateOfBirth { get; set; }
//}
//Bước 3: Tạo lớp vai trò nếu muốn tùy chỉnh
//using Microsoft.AspNetCore.Identity;

//public class ApplicationRole : IdentityRole
//{
//    // Thêm các thuộc tính tùy ý nếu cần
//}
//Bước 4: Tạo lớp DbContext kế thừa IdentityDbContext
//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;

//public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
//{
//    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
//        : base(options)
//    {
//    }

//    // Thêm DbSet khác nếu cần
//}
//Bước 5: Cấu hình dịch vụ Identity trong Startup.cs hoặc Program.cs
//using Microsoft.AspNetCore.Identity;

//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
//    .AddEntityFrameworkStores<ApplicationDbContext>()
//    .AddDefaultTokenProviders();

//builder.Services.Configure<IdentityOptions>(options =>
//{
//    // Cấu hình các tùy chọn password, lockout, v.v.
//});
//Bước 6: Tạo Migration và cập nhật CSDL
//dotnet ef migrations add InitIdentity
//dotnet ef database update
//Bước 7: Sử dụng trong controller hoặc service
//using BookApp.Controllers;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;

//private readonly UserManager<ApplicationUser> _userManager;

//public AccountController(UserManager<ApplicationUser> userManager)
//{
//    _userManager = userManager;
//}

//public async Task<IActionResult> Register(RegisterViewModel model)
//{
//    var user = new ApplicationUser
//    {
//        UserName = model.Email,
//        Email = model.Email,
//        FullName = model.FullName
//    };

//    var result = await _userManager.CreateAsync(user, model.Password);
//    if (result.Succeeded)
//    {
//        // xử lý tiếp
//    }
//}

