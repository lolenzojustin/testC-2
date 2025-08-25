using Microsoft.AspNetCore.Http;

namespace DemoApp.Domain.Exceptions;

public  class ForbiddenException : BaseException
{
    public ForbiddenException(string message)
        : base("Forbidden", message)
    {
        StatusCode = StatusCodes.Status403Forbidden;
    }
}
