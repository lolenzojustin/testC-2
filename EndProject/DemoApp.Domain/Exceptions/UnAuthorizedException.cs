using Microsoft.AspNetCore.Http;

namespace DemoApp.Domain.Exceptions;

public  class UnAuthorizedException : BaseException
{
    public UnAuthorizedException(string message)
        : base("UnAuthorized", message)
    {
        StatusCode = StatusCodes.Status401Unauthorized;
    }
}
