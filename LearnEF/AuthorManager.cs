using LearnEF.Entities;
using LearnEF.Models;
using LearnEF.Models.Authors;
using LearnEF.Models.Books;
using LearnEF.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF
{
    public class AuthorManager // chứa các hàm Giao diện người dùng (UI)
    {
        private readonly AuthorService _authorService; //Từ khóa readonly trong C# được dùng để khai báo một biến chỉ có thể được gán giá trị một lần duy nhất,
        private readonly BookService _bookService; //

        public AuthorManager()
        {
            _authorService = new AuthorService();
            _bookService = new BookService();
        }
        //Đúng, quy trình sẽ chạy theo thứ tự như sau:

        //Create() trong AuthorManager được gọi trước:

        //Lớp AuthorManager là nơi xử lý giao diện người dùng(trong trường hợp này là giao diện console). Khi người dùng nhập thông tin(ví dụ, tên tác giả), hàm Create() trong AuthorManager sẽ nhận dữ liệu từ người dùng.

        //Sau khi nhận dữ liệu từ người dùng, hàm này sẽ gọi hàm Create() trong AuthorService để tiếp tục xử lý việc tạo mới tác giả và lưu vào cơ sở dữ liệu.

        //Create() trong AuthorService được gọi sau:

        //Lớp AuthorService thực hiện logic nghiệp vụ, bao gồm việc tạo đối tượng Author từ CreateAuthorViewModel, sau đó thêm vào cơ sở dữ liệu thông qua Entity Framework(_context.Set<Author>().Add(...)).

        //Sau khi thêm tác giả mới vào cơ sở dữ liệu, phương thức này sẽ gọi _context.SaveChanges() để lưu lại thay đổi.


        public void Init() // hàm khởi tạo để chạy chương trình quản lý author
        {
            var isContinue = true; // biến xác định xem người dùng có muốn tiếp tục chương trình không
            while (isContinue) // vòng lặp sẽ tiếp tục chạy khi isContinue là true
            {
                Console.WriteLine("Please choose the option: 1- create author ; 2-update author ; 3-delete author ; 4-get all auhtor; "); // yêu cầu người dùng chọn tùy chọn
                Console.WriteLine("5- get all books");
                var option = int.Parse(Console.ReadLine()); // đọc giá trị người dùng nhập vào và chuyển nó thành kiểu int

                switch (option) // lựa chọn các option dựa trên giá trị người dùng nhập vào
                {
                    case 1: Create(); break; // nếu chọn 1, gọi phương thức Create()
                    case 2: Update(); break; // nếu chọn 2, gọi phương thức Update()
                    case 3: Delete(); break; // nếu chọn 3, gọi phương thức Delete()
                    case 4: GetAll(); break; // nếu chọn 4, gọi phương thức GetAll()
                    case 5: GetAllBooks(); break; // nếu chọn 5, gọi phương thức GetAllBooks() để lấy danh sách sách
                    default: // nếu option không hợp lệ
                        Console.WriteLine("Option is not correct"); // thông báo tùy chọn không hợp lệ
                        break;
                }

                Console.WriteLine("Do you want to continues? y/n"); // hỏi người dùng có muốn tiếp tục không
                isContinue = Console.ReadLine() == "y"; // nếu người dùng nhập 'y', tiếp tục vòng lặp, nếu không thì dừng
            }
        }
        private void Create() // hàm để tạo mới author trên console (Giao diện người dùng (UI))
        {
            Console.WriteLine("Input author name"); // yêu cầu người dùng nhập tên tác giả
            var authorName = Console.ReadLine(); // đọc tên tác giả từ người dùng
            var model = new CreateAuthorViewModel() { Name = authorName }; // tạo một đối tượng model với tên tác giả
            try // do kết nối database có thể gặp lỗi, nên sử dụng try-catch để xử lý ngoại lệ
            {
                _authorService.Create(model); // gọi phương thức Create từ AuthorService để tạo tác giả
                Console.WriteLine($"Create author {authorName} successfully! "); // thông báo tạo tác giả thành công
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message); // nếu có lỗi, hiển thị thông báo lỗi
            }

        }

        private void GetAll() // hàm để lấy tất cả author và các book của author đó trên console (Giao diện người dùng (UI))
        {
            var result = _authorService.GetAllAuthorAndBooks(); // Gọi phương thức GetAllAuthorAndBooks từ _authorService để lấy danh sách tác giả và sách của họ.

            foreach (var item in result) // Lặp qua từng tác giả trong danh sách kết quả (result).
            {
                Console.WriteLine($"{item.Id} - {item.Name}"); // In ra Id và tên của tác giả.
                if (item.Books != null && item.Books.Any()) // Kiểm tra nếu tác giả có sách và danh sách sách không rỗng.
                {
                    foreach (var book in item.Books) // Lặp qua tất cả các sách của tác giả.
                    {
                        Console.WriteLine(book); // In ra tên hoặc thông tin sách.
                    }
                }

                Console.WriteLine("---------------------"); // In dấu phân cách sau khi in thông tin về mỗi tác giả.
            }
        }

        private void Update() // hàm để cập nhật author trên console (Giao diện người dùng (UI))
        {
            Console.WriteLine("Please select the author Id"); // yêu cầu người dùng nhập ID của tác giả cần cập nhật

            GetAll(); // gọi hàm GetAll để in ra danh sách các tác giả

            var id = Guid.Parse(Console.ReadLine()); // đọc ID tác giả từ người dùng và chuyển thành kiểu Guid
            Console.WriteLine("Input the new author name"); // yêu cầu người dùng nhập tên mới cho tác giả
            var newName = Console.ReadLine(); // đọc tên mới của tác giả
            var model = new UpdateAuthorViewModel() // tạo mới đối tượng model với thông tin ID và tên mới
            {
                Id = id,
                Name = newName
            };
            try // do kết nối database có thể gặp lỗi, nên sử dụng try-catch để xử lý ngoại lệ
            {
                _authorService.Update(model); // gọi phương thức Update từ service để cập nhật thông tin tác giả
                Console.WriteLine("update successfully");// thông báo cập nhật thành công
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);// nếu có lỗi, in ra thông báo lỗi
            }
        }

        private void Delete() // hàm để xóa author trên console (Giao diện người dùng (UI))
        {
            Console.WriteLine("Please select the author Id"); // yêu cầu người dùng nhập ID của tác giả cần xóa

            GetAll();// gọi hàm GetAll để in ra danh sách các tác giả

            var id = Guid.Parse(Console.ReadLine()); // đọc ID tác giả từ người dùng và chuyển thành kiểu Guid

            try// do kết nối database có thể gặp lỗi, nên sử dụng try-catch để xử lý ngoại lệ
            {
                _authorService.Delete(id); // gọi phương thức Delete từ service để xóa tác giả
                Console.WriteLine("delete successfully"); // thông báo xóa thành công
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);// nếu có lỗi, in ra thông báo lỗi
            }
        }

        private void GetAllBooks() // Định nghĩa phương thức GetAllBooks để lấy tất cả sách
        {
            var query = new BookSearchQuery(); // Khởi tạo đối tượng BookSearchQuery để lưu trữ các tham số tìm kiếm
            query.PageIndex = 2; // Đặt chỉ số trang tìm kiếm (tại trang thứ 2)
            var result = _bookService.GetPagination(query); // Gọi phương thức GetPagination của _bookService để lấy kết quả phân trang với query
            foreach (var item in result.Data) // Duyệt qua từng mục sách trong dữ liệu trả về
            {
                Console.WriteLine($"{item.Id} - {item.Name} - {item.AuthorName}"); // In ra ID, tên sách và tên tác giả của mỗi sách
            }
            Console.WriteLine($"total page: {result.Total}"); // In ra tổng số trang của kết quả phân trang
        }
    }
}
