using BookApp.Models; // Nhập mô hình dữ liệu về sách
using BookApp.Models.Books; // Nhập mô hình dữ liệu về sách và các thông tin liên quan

namespace BookApp.Services // Định nghĩa không gian tên cho các dịch vụ trong ứng dụng
{
    public interface IBookService // Định nghĩa interface IBookService cho các dịch vụ liên quan đến sách
    {
        Task Add(CreateBookViewModel model); // Phương thức thêm sách mới
        Task<List<BookViewModel>> GetAll(); // Phương thức lấy tất cả sách
        Task<List<BookViewModel>> GetAll1(); // Phương thức lấy tất cả sách (phương thức phụ, có thể trùng với phương thức GetAll)
        Task<Pagination<BookViewModel>> GetPagination(BookSearchQuery query); // Phương thức phân trang và tìm kiếm sách
        Task<BookViewModel> GetById(Guid id); // Phương thức lấy sách theo ID
        Task Update(UpdateBookViewModel model); // Phương thức cập nhật thông tin sách
        Task Delete(Guid id); // Phương thức xóa sách theo ID
    }
}
