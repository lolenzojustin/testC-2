using BookApp.Models.Authors; // Nhập mô hình dữ liệu về tác giả

namespace BookApp.Services // Định nghĩa không gian tên cho các dịch vụ trong ứng dụng
{
    public interface IAuthorService // Định nghĩa interface IAuthorService để quản lý các tác vụ liên quan đến tác giả
    {
        Task Create(CreateAuthorViewModel model); // Phương thức tạo tác giả mới
        Task Update(UpdateAuthorViewModel model); // Phương thức cập nhật thông tin tác giả
        Task Delete(Guid id); // Phương thức xóa tác giả theo ID
        Task<List<AuthorViewModel>> GetAll(); // Phương thức lấy tất cả tác giả
        Task<List<AuthorViewModel>> GetAllAuthorAndBooks(); // Phương thức lấy tất cả tác giả và các cuốn sách của họ
        Task<AuthorViewModel> GetById(Guid id); // Phương thức lấy thông tin tác giả theo ID
    }
}
