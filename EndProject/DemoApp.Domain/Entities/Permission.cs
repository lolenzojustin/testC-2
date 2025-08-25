using DemoApp.Domain.Abstractions;
using System;
using System.ComponentModel.DataAnnotations.Schema;
//Lớp Permission.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho quyền (permission) trong hệ thống. Đây là một phần quan trọng của hệ thống phân quyền người dùng
//Code: Mã của quyền, kiểu string. Mỗi quyền sẽ có một mã định danh riêng, giúp nhận diện quyền đó trong hệ thống.

//Name: Tên của quyền, kiểu string. Đây là tên mô tả quyền trong hệ thống, ví dụ: "Quyền quản lý người dùng".

//Index: Chỉ số của quyền, kiểu int. Thuộc tính này có thể được sử dụng để sắp xếp các quyền theo một thứ tự cụ thể.

//ParentCode: Mã quyền cha, kiểu string. Đây là một mã liên kết đến quyền cấp trên trong hệ thống phân quyền. Nếu quyền này không có quyền cha, giá trị của nó sẽ là một chuỗi rỗng.

namespace DemoApp.Domain.Entities
{
    [Table("Permissions")]
    public class Permission : DomainEntity<Guid>
	{
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Index { get; set; }
        public string ParentCode { get; set; } = string.Empty;

    }
}
