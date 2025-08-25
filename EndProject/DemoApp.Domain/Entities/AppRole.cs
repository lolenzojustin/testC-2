using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoApp.Domain.Entities;
//Lớp AppRole.cs trong ASP.NET Core Identity được sử dụng để định nghĩa một vai trò (role) tùy chỉnh trong hệ thống
//Lớp AppRole kế thừa từ IdentityRole<Guid>: Điều này cho phép lớp AppRole sử dụng các thuộc tính và phương thức của IdentityRole, ví dụ như Name, NormalizedName, và các tính năng liên quan đến vai trò của người dùng trong hệ thống.

//Kết nối với cơ sở dữ liệu: Bằng cách sử dụng Entity Framework, các đối tượng của lớp AppRole sẽ được ánh xạ với bảng AspNetRoles trong cơ sở dữ liệu.
public class AppRole : IdentityRole<Guid>
{

}
