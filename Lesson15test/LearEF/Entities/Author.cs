using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearEF.Entities
{
    [Table("Authors")] // ánh xạ bảng Authors trong cơ sở dữ liệu với thực thể Author
    public class Author : BaseEntities<Guid> // kế thừa từ BaseEntities với kiểu dữ liệu Guid, Author là 1 thực thể trong hệ thống
    {
        [Column(TypeName = "nvarchar(500)")] // ánh xạ cột Name trong bảng Authors với kiểu dữ liệu nvarchar(500).Thay đổi kiểu dữ liệu của cột Name trong bảng Authors thành nvarchar(500)
        //TypeName là thuộc tính để xác định kiểu dữ liệu của cột trong cơ sở dữ liệu
        public string Name { get; set; } = string.Empty; // tên của tác giả, kiểu dữ liệu là string
        //string.Empty là giá trị mặc định của Name, nếu không gán giá trị thì Name sẽ là chuỗi rỗng
        public List<Book> Books { get; set; } = new List<Book>(); // danh sách các sách của tác giả, kiểu dữ liệu là List<Book>, khởi tạo giá trị mặc định là 1 danh sách rỗng 
    }
}
