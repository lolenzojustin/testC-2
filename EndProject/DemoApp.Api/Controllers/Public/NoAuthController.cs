using DemoApp.Api.Controllers.Base;
using DemoApp.Domain.Abstractions.ApplicationServices;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Api.Controllers.Public
{

    public class NoAuthController : NoAuthorizeController
    {
        private readonly IUserService _userService;
        public NoAuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Route("login")]
        public async Task<AuthorizedResponseModel> Login([FromBody] LoginViewModel model)
        {
            var result = await _userService.Login(model);
            return result;
        }
       
        [HttpPost]
        [Route("register-customer")]
        public async Task<ResponseResult> RegisterCustomer([FromBody] RegisterUserViewModel model)
        {
            var result = await _userService.RegisterCustomer(model);
            return result;
        }
    }
}
