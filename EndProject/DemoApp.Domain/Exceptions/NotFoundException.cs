using Microsoft.AspNetCore.Http;

namespace DemoApp.Domain.Exceptions;
//File NotFoundException.cs chứa lớp NotFoundException, kế thừa từ lớp BaseException.Lớp này được thiết kế để xử lý các ngoại lệ khi tài nguyên không được tìm thấy trong ứng dụng (lỗi HTTP 404 - Not Found).
//Lớp NotFoundException:

//Lớp này kế thừa từ BaseException, nghĩa là nó sẽ kế thừa tất cả các thuộc tính và phương thức của lớp BaseException, chẳng hạn như Title, Message, và StatusCode.

//Lớp NotFoundException được sử dụng để chỉ ra khi một tài nguyên hoặc đối tượng không được tìm thấy trong hệ thống (thường là lỗi HTTP 404).
public class NotFoundException : BaseException
{
    public NotFoundException(string message)
        : base("Not Found", message)
    {
        StatusCode = StatusCodes.Status404NotFound;
    }
}
