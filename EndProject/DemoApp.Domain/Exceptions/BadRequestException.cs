using Microsoft.AspNetCore.Http;

namespace DemoApp.Domain.Exceptions;
//BadRequestException.cs chứa lớp BadRequestException kế thừa từ lớp BaseException.Lớp này được sử dụng để tạo ra một loại ngoại lệ(exception) đặc biệt trong trường hợp yêu cầu HTTP không hợp lệ(400 Bad Request).
//Lớp BadRequestException được sử dụng để tạo ra một loại ngoại lệ riêng biệt cho lỗi yêu cầu không hợp lệ trong ứng dụng, với mã trạng thái HTTP là 400 (Bad Request). Nó kế thừa từ BaseException để tái sử dụng các tính năng của lớp cơ sở, đồng thời bổ sung mã trạng thái HTTP phù hợp và thông điệp lỗi mô tả.
public class BadRequestException : BaseException
{
    public BadRequestException(string message)
        : base("Bad Request", message)
    {
        StatusCode = StatusCodes.Status400BadRequest;
    }
}
