using System.ComponentModel.DataAnnotations.Schema;
using DemoApp.Domain.Abstractions;
//Lớp RolePermission.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho mối quan hệ giữa vai trò (role) và quyền (permission) trong hệ thống.
//Lớp này thường được sử dụng để xác định các quyền mà mỗi vai trò có thể sở hữu trong hệ thống phân quyền.
//RoleId: ID của vai trò, kiểu Guid. Đây là khóa ngoại (foreign key) liên kết với bảng Role, xác định vai trò mà quyền này được gán cho.

//PermissionCode: Mã quyền, kiểu string. Đây là mã duy nhất của quyền mà vai trò này được phép truy cập hoặc thực hiện.
namespace DemoApp.Domain.Entities
{
    [Table("RolesPermissions")]
    public class RolePermission : DomainEntity<Guid>
	{
        public Guid RoleId { get; set; }
        public string PermissionCode { get; set; } = string.Empty;
    }
}
