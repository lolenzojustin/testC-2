namespace BookApp.Models // Định nghĩa không gian tên cho các mô hình trong ứng dụng BookApp
{
    public class ErrorViewModel // Lớp ViewModel để hiển thị thông tin lỗi
    {
        public string? RequestId { get; set; } // Thuộc tính RequestId để lưu trữ mã yêu cầu (ID) của lỗi, có thể là null

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId); // Thuộc tính tính toán để kiểm tra xem RequestId có tồn tại và không rỗng không
    }
}
