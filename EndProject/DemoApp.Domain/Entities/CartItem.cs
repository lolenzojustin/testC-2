using DemoApp.Domain.Abstractions;
using DemoApp.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
//Lớp CartItem.cs  định nghĩa một thực thể (entity) đại diện cho các sản phẩm trong giỏ hàng.
//VariantId: Là ID của biến thể sản phẩm, kiểu Guid, sẽ kết nối với sản phẩm trong giỏ hàng.

//VariantName: Tên của biến thể sản phẩm, kiểu string, ánh xạ tới cột nvarchar(1000) trong cơ sở dữ liệu.

//PurchasePrice: Giá mua của sản phẩm, kiểu decimal(18,2), lưu trữ giá trị với độ chính xác cao.

//UserId: Là ID của người dùng, kiểu Guid, đại diện cho người sở hữu giỏ hàng này.

//Quantity: Số lượng của sản phẩm trong giỏ hàng, kiểu int, lưu trữ số lượng sản phẩm.

//CreatedDate và UpdatedDate: Lưu trữ thời gian tạo và thời gian cập nhật của mục giỏ hàng.

//CreatedBy và UpdatedBy: Là Guid của người tạo và người cập nhật mục giỏ hàng này.

//Status: Trạng thái của mục giỏ hàng, kiểu EntityStatus, có thể là các trạng thái như "Đang chờ", "Đã thanh toán", v.v.
namespace DemoApp.Domain.Entities
{
    [Table("CartItems")]
    public class CartItem : DomainEntity<Guid>, IAuditTable
    {
        public Guid VariantId { get; set; }

        [Column(TypeName = "nvarchar(1000)")]
        public string VariantName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }
        public Guid UserId { get; set; }
        public int Quantity { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public EntityStatus Status { get; set; }
    }
}
