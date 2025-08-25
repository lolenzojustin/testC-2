using LearnEF.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//ví dụ muốn thêm 1 cột ngày xuất bản vào bảng Book trong sql sever thì các bước làm sẽ là:
//1. thêm 1 trường là ngày xuát bản trong class Book trong C#
//2. add-migration PublishedDate //   - Tạo ra 1 file migration trong thư mục Migrations, file này sẽ chứa các lệnh để cập nhật cơ sở dữ liệu
//3. update-database // - Cập nhật cơ sở dữ liệu bằng cách chạy các lệnh trong file migration vừa tạo ra, thêm cột PublishedDate vào bảng Book trong cơ sở dữ liệu

namespace LearEF.Entities
{
    [Table("Books")] // ánh xạ bảng Books trong cơ sở dữ liệu với thực thể Book
    //Khi thay đổi thông tin database thì phải thay đôi trong C# Chứ không được thay đổi trong SQL sever. Vì thay C# mới đúng luồng
    public class Book : BaseEntities<Guid> // kế thừa từ BaseEntities với kiểu dữ liệu Guid, Book là 1 thực thể trong hệ thống
    {
        [Column(TypeName = "nvarchar(500)")] // ánh xạ cột Name trong bảng Books với kiểu dữ liệu nvarchar(500) // thay đổi kiểu dữ liệu của cột Name trong bảng Books thành nvarchar(500)
        public string Name { get; set; } = string.Empty; // tên của sách, kiểu dữ liệu là string
        public Guid AuthorId { get; set; } // Id của tác giả, kiểu dữ liệu là Guid
        //public DateTime PublishedDate { get; set; } // Ngày xuất bản của sách, kiểu dữ liệu là DateTime

        //Kết nối khóa ngoại giữa Book và Author. 1 Book chỉ có 1 Author, nhưng 1 Author có thể có nhiều Book
        [ForeignKey("AuthorId")] // ánh xạ khóa ngoại AuthorId với thực thể Author
        // ForeignKey là thuộc tính để ánh xạ khóa ngoại giữa 2 thực thể
        public Author Author { get; set; } // cách để 1 book chỉ có 1 Author, Author là 1 thực thể trong hệ thống, kiểu dữ liệu là Author
    }
}
