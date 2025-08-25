namespace DemoApp.Domain.Exceptions;
//Lớp BaseException cung cấp một cấu trúc chung cho các ngoại lệ trong ứng dụng.Lớp này giúp:

//Lưu trữ thông tin chung về lỗi, bao gồm tiêu đề(Title) và thông điệp lỗi(message).

//Đặt mã trạng thái HTTP(StatusCode), có thể được sử dụng để phản hồi với các mã lỗi HTTP phù hợp.

//Các lớp ngoại lệ cụ thể như BadRequestException hoặc NotFoundException có thể kế thừa BaseException để sử dụng các thuộc tính và phương thức chung này.
public abstract class BaseException : Exception
{
    protected BaseException(string title, string message)
        : base(message) =>
        Title = title;

    public string Title { get; }
    public int StatusCode { get; set; }
}
