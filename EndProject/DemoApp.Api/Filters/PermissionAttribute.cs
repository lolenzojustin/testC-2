using DemoApp.Domain.Entities;
using DemoApp.Domain.Exceptions;
using DemoApp.Domain.Models.Users;
using DemoApp.Domain.Utility;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DemoApp.Api.Filters
{
    public class PermissionAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _permission;
        /// <param name="permissions"></param>
        public PermissionAttribute(
            string permission)
        {
            _permission = permission;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var currentUser = HelperUtility.GetValueHeader<UserProfileModel>(context.HttpContext.Request,CommonConstants.Header.CurrentUser);
            var userPermissions = currentUser?.Permissions;

            if (userPermissions == null)
            {
                throw new ForbiddenException("not allow");
            }
            else
            {
                if (!userPermissions.Any(s=> s.Equals(_permission)))
                {
                    throw new ForbiddenException("not allow");
                }
            }
        }
       
    }

}