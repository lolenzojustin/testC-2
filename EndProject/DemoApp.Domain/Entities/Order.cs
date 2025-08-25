using DemoApp.Domain.Abstractions;
using System.ComponentModel.DataAnnotations.Schema;
using DemoApp.Domain.Enums;
using System;
//Lớp Order.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho đơn hàng trong cơ sở dữ liệu.
//UserId: ID người dùng, kiểu Guid, xác định người dùng thực hiện đơn hàng.

//ShippingAddress: Địa chỉ giao hàng của đơn hàng, kiểu string, được ánh xạ tới cột nvarchar(1000) trong cơ sở dữ liệu.

//TotalAmount: Tổng giá trị của đơn hàng, kiểu decimal(18,2), lưu trữ tổng tiền cần thanh toán.

//OrderStatus: Trạng thái đơn hàng, kiểu OrderStatus, cho phép theo dõi trạng thái của đơn hàng (chẳng hạn như "Đang xử lý", "Đã giao", "Đã hủy").

//PaymentMethod: Phương thức thanh toán cho đơn hàng, kiểu PaymentMethod, đại diện cho cách thức thanh toán (ví dụ: "Thẻ tín dụng", "Chuyển khoản ngân hàng").

//OrderDetails: Một mối quan hệ một-nhiều với bảng OrderDetail. Một đơn hàng có thể bao gồm nhiều chi tiết đơn hàng (sản phẩm và số lượng).

//Thông tin kiểm toán (Audit Information):

//CreatedDate và UpdatedDate: Thời gian tạo và thời gian cập nhật của đơn hàng.

//CreatedBy và UpdatedBy: ID của người tạo và người cập nhật.

//Status: Trạng thái của đơn hàng, kiểu EntityStatus, có thể là các trạng thái như "Đang hoạt động", "Đã xóa", v.v.
namespace DemoApp.Domain.Entities
{
    [Table("Orders")]
    public class Order : DomainEntity<Guid>, IAuditTable
    {
        public Guid UserId { get; set; }

        [Column(TypeName = "nvarchar(1000)")]
        public string ShippingAddress { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } 
        public OrderStatus OrderStatus { get; set; } 
        public PaymentMethod PaymentMethod { get; set; } 
        public  ICollection<OrderDetail> OrderDetails { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public EntityStatus Status { get; set; }

    }
}
