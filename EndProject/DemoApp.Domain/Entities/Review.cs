using DemoApp.Domain.Abstractions;
using DemoApp.Domain.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.ComponentModel.DataAnnotations.Schema;
//Lớp Review.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho đánh giá của sản phẩm
//ReviewerName: Tên người đánh giá, kiểu string, được ánh xạ tới cột nvarchar(1000) trong cơ sở dữ liệu.

//Email: Địa chỉ email của người đánh giá, kiểu string, ánh xạ tới cột nvarchar(1000).

//Content: Nội dung đánh giá, kiểu string, ánh xạ tới cột ntext, dùng để lưu trữ thông tin chi tiết về đánh giá của người dùng.

//Rating: Điểm đánh giá của sản phẩm, kiểu int, lưu trữ điểm số (ví dụ: từ 1 đến 5 sao).

//ProductId: ID của sản phẩm mà đánh giá này thuộc về, kiểu Guid. Đây là khóa ngoại liên kết với bảng Product.

//Product: Mối quan hệ giữa Review và Product. Mỗi đánh giá thuộc về một sản phẩm cụ thể.

//Thông tin kiểm toán (Audit Information):

//CreatedDate và UpdatedDate: Thời gian tạo và thời gian cập nhật của đánh giá.

//CreatedBy và UpdatedBy: ID của người tạo và người cập nhật đánh giá.

//Status: Trạng thái của đánh giá, kiểu EntityStatus, có thể là "Đang chờ", "Đã duyệt", "Đã xóa", v.v.
namespace DemoApp.Domain.Entities
{
    [Table("Reviews")]
    public class Review : DomainEntity<Guid>, IAuditTable
    {

        [Column(TypeName = "nvarchar(1000)")]
        public string ReviewerName { get; set; }

        [Column(TypeName = "nvarchar(1000)")]
        public string? Email { get; set; }

        [Column(TypeName = "ntext")]
        public string? Content { get; set; }
        public int Rating { get; set; }

        public Guid ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public EntityStatus Status { get; set; }

    }
}

