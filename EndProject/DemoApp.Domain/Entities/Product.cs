using DemoApp.Domain.Abstractions;
using DemoApp.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
//Lớp Product.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho sản phẩm trong cơ sở dữ liệu
//Name: Tên của sản phẩm, kiểu string, được ánh xạ tới cột nvarchar(1000) trong cơ sở dữ liệu.

//Detail: Chi tiết mô tả về sản phẩm, kiểu string, có thể lưu thông tin chi tiết về sản phẩm.

//Description: Mô tả sản phẩm, kiểu string, cung cấp thông tin mô tả tổng quan về sản phẩm.

//ImageJson: Chuỗi JSON lưu trữ thông tin hình ảnh của sản phẩm, có thể bao gồm các liên kết đến hình ảnh hoặc thông tin chi tiết về hình ảnh sản phẩm.

//CategoryId: ID của danh mục mà sản phẩm thuộc về, kiểu Guid. Đây là khóa ngoại (foreign key) liên kết với bảng Category.

//Category: Mối quan hệ giữa Product và Category. Mỗi sản phẩm thuộc về một danh mục.

//Reviews: Một mối quan hệ một-nhiều với bảng Review. Một sản phẩm có thể có nhiều đánh giá.

//Variants: Một mối quan hệ một-nhiều với bảng Variant. Mỗi sản phẩm có thể có nhiều biến thể (ví dụ: màu sắc, kích thước).

//Thông tin kiểm toán (Audit Information):

//CreatedDate và UpdatedDate: Thời gian tạo và thời gian cập nhật của sản phẩm.

//CreatedBy và UpdatedBy: ID của người tạo và người cập nhật sản phẩm.

//Status: Trạng thái của sản phẩm, kiểu EntityStatus, có thể bao gồm các trạng thái như "Đang hoạt động", "Đã xóa", v.v.
namespace DemoApp.Domain.Entities
{
    [Table("Products")]
    public class Product : DomainEntity<Guid>, IAuditTable
    {
        [Column(TypeName = "nvarchar(1000)")]
        public string Name { get; set; }

        [Column(TypeName = "ntext")]
        public string? Detail { get; set; }

        [Column(TypeName = "ntext")]
        public string? Description { get; set; }

        public string? ImageJson { get; set; }

        public Guid CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; }

        public ICollection<Review> Reviews { get; set; }

        public ICollection<Variant> Variants { get; set; }

        

        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public EntityStatus Status { get; set; }

    }
}
