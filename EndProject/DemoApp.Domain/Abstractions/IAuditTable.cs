using DemoApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
//Lớp IAuditTable.cs trong ứng dụng của bạn định nghĩa một interface cho các thực thể cần hỗ trợ thông tin kiểm toán (audit information)
//Các thực thể có thể kế thừa interface này để đảm bảo rằng chúng có các thuộc tính cần thiết để theo dõi các thay đổi về thời gian và người thực hiện
//CreatedDate: Thời gian tạo đối tượng, kiểu DateTime?. Thuộc tính này lưu trữ thời gian mà đối tượng được tạo ra.

//CreatedBy: ID của người tạo đối tượng, kiểu Guid?. Thuộc tính này lưu trữ thông tin người tạo đối tượng.

//UpdatedDate: Thời gian cập nhật đối tượng, kiểu DateTime?. Thuộc tính này lưu trữ thời gian mà đối tượng đã được cập nhật.

//UpdatedBy: ID của người cập nhật đối tượng, kiểu Guid?. Thuộc tính này lưu trữ thông tin người đã thực hiện việc cập nhật.

//Status: Trạng thái của đối tượng, kiểu EntityStatus. Thuộc tính này có thể dùng để theo dõi trạng thái của đối tượng (ví dụ: "Đang hoạt động", "Đã xóa", v.v.).
namespace DemoApp.Domain.Abstractions
{
    internal interface IAuditTable
    {
        public DateTime? CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public EntityStatus Status { get; set; }
    }
}
