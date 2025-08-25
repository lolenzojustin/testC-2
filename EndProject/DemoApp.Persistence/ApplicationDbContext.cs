using DemoApp.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace DemoApp.Persistence;
//Lớp ApplicationDbContext.cs trong ứng dụng của bạn kế thừa từ IdentityDbContext và quản lý kết nối đến cơ sở dữ liệu của ứng dụng
//cũng như định nghĩa các bảng trong cơ sở dữ liệu.Lớp này sử dụng Entity Framework Core để tương tác với cơ sở dữ liệu và cung cấp các DbSet cho các thực thể trong hệ thống.
//Kế thừa từ IdentityDbContext:
//Lớp này kế thừa từ IdentityDbContext, điều này có nghĩa là nó tích hợp với hệ thống xác thực và phân quyền của ASP.NET Core Identity.Điều này cho phép bạn quản lý người dùng(AppUser), vai trò(AppRole), và các quyền trong cơ sở dữ liệu.
//Phương thức OnModelCreating:
//Phương thức này được ghi đè để cấu hình mô hình dữ liệu của ứng dụng trước khi EF Core tạo ra cơ sở dữ liệu. Nó cho phép bạn định nghĩa các quan hệ giữa các thực thể, các ràng buộc, hoặc bất kỳ cấu hình tùy chỉnh nào cho các bảng trong cơ sở dữ liệu.

//DbSet<GeneralImage>: Quản lý bảng hình ảnh chung.

//DbSet<Product>: Quản lý bảng sản phẩm.

//DbSet<Variant>: Quản lý bảng biến thể của sản phẩm.

//DbSet<Category>: Quản lý bảng danh mục sản phẩm.

//DbSet<Order>: Quản lý bảng đơn hàng.

//DbSet<OrderDetail>: Quản lý bảng chi tiết đơn hàng.

//DbSet<CartItem>: Quản lý bảng mục giỏ hàng.

//DbSet<AppUser>: Quản lý bảng người dùng.

//DbSet<AppRole>: Quản lý bảng vai trò người dùng.

//DbSet<Permission>: Quản lý bảng quyền.

//DbSet<RolePermission>: Quản lý bảng mối quan hệ giữa vai trò và quyền.
public class ApplicationDbContext : IdentityDbContext<AppUser, AppRole, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

    }

    public DbSet<GeneralImage> GeneralImages { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Variant> Variant { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<AppRole> AppRoles { get; set; }
    public DbSet<Domain.Entities.Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolesPermissions { get; set; }

}