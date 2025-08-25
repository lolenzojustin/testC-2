using Microsoft.AspNetCore.Identity;

namespace DemoApp.Domain.Entities;
//lớp AppUser.cs định nghĩa một lớp người dùng tùy chỉnh trong ứng dụng của bạn, kế thừa từ IdentityUser<Guid>. Điều này có nghĩa là lớp AppUser sẽ có tất cả các thuộc tính cơ bản của người dùng như trong IdentityUser (ví dụ: tên người dùng, email, mật khẩu, v.v.), nhưng với kiểu ID là Guid thay vì string như mặc định.
//IsSystemUser: Là thuộc tính kiểu bool, có thể được sử dụng để xác định xem người dùng này có phải là người dùng hệ thống hay không.
public class AppUser : IdentityUser<Guid>
{
    public bool IsSystemUser { get; set; }
}
