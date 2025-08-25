using DemoApp.Domain.Abstractions;
using DemoApp.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;


//Lớp Variant.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho biến thể của sản phẩm trong cơ sở dữ liệu.
//Mỗi biến thể có thể đại diện cho các đặc điểm khác nhau của sản phẩm, chẳng hạn như kích thước, màu sắc, hoặc các yếu tố khác mà sản phẩm có thể thay đổi. 
//Name: Tên của biến thể, kiểu string, được ánh xạ tới cột nvarchar(1000) trong cơ sở dữ liệu.

//Price: Giá của biến thể, kiểu decimal(18,2), lưu trữ giá trị của biến thể.

//DiscountPrice: Giá sau khi giảm giá của biến thể, kiểu decimal(18,2), cho phép lưu trữ giá trị giảm giá nếu có.

//Quantity: Số lượng của biến thể sản phẩm, kiểu int, cho phép theo dõi số lượng biến thể trong kho.

//ImageJson: Chuỗi JSON đại diện cho hình ảnh của biến thể, có thể chứa thông tin về các hình ảnh liên quan đến biến thể này.

//CreatedDate và UpdatedDate: Thời gian tạo và cập nhật biến thể, giúp theo dõi lịch sử thay đổi của biến thể.

//CreatedBy và UpdatedBy: ID của người tạo và người cập nhật biến thể, kiểu Guid.

//Status: Trạng thái của biến thể, kiểu EntityStatus, có thể bao gồm các trạng thái như "Đang hoạt động", "Đã xóa", v.v.

//ProductId: ID của sản phẩm mà biến thể này thuộc về, kiểu Guid. Đây là khóa ngoại (foreign key) liên kết với bảng Product.

//Product: Mối quan hệ giữa Variant và Product. Mỗi biến thể thuộc về một sản phẩm cụ thể.
namespace DemoApp.Domain.Entities
{

    [Table("Variants")]
    public class Variant : DomainEntity<Guid>, IAuditTable
    {
        [Column(TypeName = "nvarchar(1000)")]
        public string Name { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; }
        public int Quantity { get; set; } = 0;
        public string? ImageJson { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public EntityStatus Status { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Guid ProductId { get; set; }
        public Product Product { get; set; }
    }
}
