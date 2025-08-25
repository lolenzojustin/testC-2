using DemoApp.Domain.Abstractions;
using DemoApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Category nghĩa là loại
//Lớp Category.cs trong ứng dụng của bạn định nghĩa một thực thể đại diện cho danh mục (category) sản phẩm trong cơ sở dữ liệu
//Name: Tên của danh mục sản phẩm, kiểu dữ liệu là string và được ánh xạ tới cột nvarchar(1000) trong cơ sở dữ liệu.

//ImageJson: Chuỗi JSON lưu trữ thông tin về hình ảnh liên quan đến danh mục.

//Products: Đây là một mối quan hệ một-nhiều giữa Category và Product. Một danh mục có thể chứa nhiều sản phẩm, do đó thuộc tính này là một ICollection<Product>, đại diện cho một tập hợp các sản phẩm thuộc danh mục đó.

//Thông tin kiểm toán (Audit Information):

//CreatedDate và UpdatedDate: Thời gian tạo và thời gian cập nhật của danh mục.

//CreatedBy và UpdatedBy: ID của người tạo và người cập nhật.

//Status: Trạng thái của danh mục, kiểu EntityStatus, có thể bao gồm các trạng thái như "Đang hoạt động", "Đã xóa", v.v.
namespace DemoApp.Domain.Entities
{

    [Table("Categories")]
    public class Category : DomainEntity<Guid>, IAuditTable
    {
        [Column(TypeName = "nvarchar(1000)")]
        public string Name { get; set; }
        public string? ImageJson { get; set; }
        public ICollection<Product> Products { get; set; }

        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public EntityStatus Status { get; set; }
    }
}
