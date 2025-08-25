using DemoApp.Domain.Abstractions;
using DemoApp.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
//Lớp OrderDetail.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho chi tiết của đơn hàng,
//UserId: ID người dùng, kiểu Guid, đại diện cho người dùng tạo ra đơn hàng này.

//VariantName: Tên của biến thể sản phẩm (ví dụ: màu sắc, kích thước), kiểu string, được ánh xạ tới cột nvarchar(1000) trong cơ sở dữ liệu.

//PurchasePrice: Giá mua của sản phẩm trong chi tiết đơn hàng, kiểu decimal(18,2), lưu trữ giá trị chính xác của mỗi sản phẩm.

//Quantity: Số lượng của sản phẩm trong chi tiết đơn hàng, kiểu int.

//VariantId: ID của biến thể sản phẩm, kiểu Guid, kết nối với bảng Variants trong cơ sở dữ liệu.

//OrderId: ID của đơn hàng mà chi tiết này thuộc về, kiểu Guid. Đây là khóa ngoại (foreign key) liên kết với bảng Order.

//Order: Mối quan hệ giữa OrderDetail và Order. Mỗi chi tiết đơn hàng thuộc về một đơn hàng cụ thể.

//Thông tin kiểm toán (Audit Information):

//CreatedDate và UpdatedDate: Thời gian tạo và thời gian cập nhật của chi tiết đơn hàng.

//CreatedBy và UpdatedBy: ID của người tạo và người cập nhật chi tiết đơn hàng này.

//Status: Trạng thái của chi tiết đơn hàng, kiểu EntityStatus, có thể bao gồm các trạng thái như "Đang xử lý", "Đã giao", "Đã hủy", v.v.
namespace DemoApp.Domain.Entities
{
    [Table("OrderDetails")]
    public class OrderDetail : DomainEntity<Guid>, IAuditTable
    {
        public Guid UserId { get; set; }

        [Column(TypeName = "nvarchar(1000)")]
        public string VariantName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        public int Quantity { get; set; }

        public Guid VariantId { get; set; }

        public Guid OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }

        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public EntityStatus Status { get; set; }

    }
}
