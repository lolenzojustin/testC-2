using DemoApp.Domain.Abstractions;
using DemoApp.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;

//Lớp GeneralImage.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho hình ảnh chung (general image) trong cơ sở dữ liệu.
//Name: Tên của hình ảnh, kiểu dữ liệu là string, được ánh xạ tới cột nvarchar(1000) trong cơ sở dữ liệu.

//Url: Địa chỉ URL của hình ảnh, kiểu dữ liệu là string, lưu trữ đường dẫn tới hình ảnh.

//CreatedDate và UpdatedDate: Thời gian tạo và thời gian cập nhật của hình ảnh. Chúng giúp theo dõi lịch sử thay đổi của hình ảnh.

//CreatedBy và UpdatedBy: ID của người tạo và người cập nhật, kiểu Guid.

//Status: Trạng thái của hình ảnh, kiểu EntityStatus. Trạng thái này có thể bao gồm các trạng thái như "Đang hoạt động", "Đã xóa", v.v.
namespace DemoApp.Domain.Entities
{

    [Table("GeneralImages")]
    public class GeneralImage : DomainEntity<Guid>, IAuditTable
    {
        [Column(TypeName = "nvarchar(1000)")]
        public string Name { get; set; }

        [Column(TypeName = "nvarchar(1000)")]
        public string Url { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public EntityStatus Status { get; set; }
    }
}
