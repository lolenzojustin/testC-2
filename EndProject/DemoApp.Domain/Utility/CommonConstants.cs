using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
//CommonConstants.cs trong đoạn mã bạn cung cấp chứa các hằng số dùng chung trong ứng dụng, đặc biệt là các hằng số liên quan đến quyền truy cập (permissions) của người dùng và các thực thể khác trong hệ thống.
//Lớp Header:

//public const string CurrentUser = "CurrentUser";: Lớp này định nghĩa một hằng số CurrentUser, được sử dụng để lưu trữ thông tin về người dùng hiện tại trong ứng dụng. Đây là cách đơn giản để truy xuất và sử dụng tên của người dùng đang đăng nhập trong hệ thống.

//Lớp Permissions:

//Lớp này định nghĩa các hằng số quyền truy cập cho các thực thể trong hệ thống như người dùng, vai trò, sản phẩm, biến thể của sản phẩm và danh mục. Mỗi hằng số tương ứng với một quyền cụ thể, ví dụ:

//USER_PERMISSION: Quyền truy cập thông tin người dùng.

//ADD_USER_PERMISSION: Quyền thêm người dùng mới vào hệ thống.

//UPDATE_USER_PERMISSION: Quyền sửa đổi thông tin người dùng.

//DELETE_USER_PERMISSION: Quyền xóa người dùng.

//VIEW_USER_PERMISSION: Quyền xem thông tin người dùng.

//Các quyền tương tự cũng được định nghĩa cho các thực thể khác như ROLE, PRODUCT, VARIANT, và CATEGORY. Mỗi thực thể có các quyền khác nhau: thêm(ADD_), sửa đổi(UPDATE_), xóa(DELETE_), và xem(VIEW_).
namespace DemoApp.Domain.Utility
{
    public static class CommonConstants
    {
        public class Header
        {
            public const string CurrentUser = "CurrentUser";
        }
        public class  Permissions
        {
            public const string USER_PERMISSION = "USER_PERMISSION";
            public const string ADD_USER_PERMISSION = "ADD_USER_PERMISSION";
            public const string UPDATE_USER_PERMISSION = "UPDATE_USER_PERMISSION";
            public const string DELETE_USER_PERMISSION = "DELETE_USER_PERMISSION";
            public const string VIEW_USER_PERMISSION = "VIEW_USER_PERMISSION";

            public const string ROLE_PERMISSION = "ROLE_PERMISSION";
            public const string ADD_ROLE_PERMISSION = "ADD_ROLE_PERMISSION";
            public const string UPDATE_ROLE_PERMISSION = "UPDATE_ROLE_PERMISSION";
            public const string DELETE_ROLE_PERMISSION = "DELETE_ROLE_PERMISSION";
            public const string VIEW_ROLE_PERMISSION = "VIEW_ROLE_PERMISSION";

            public const string PRODUCT_PERMISSION = "PRODUCT_PERMISSION";
            public const string ADD_PRODUCT_PERMISSION = "ADD_PRODUCT_PERMISSION";
            public const string UPDATE_PRODUCT_PERMISSION = "UPDATE_PRODUCT_PERMISSION";
            public const string DELETE_PRODUCT_PERMISSION = "DELETE_PRODUCT_PERMISSION";
            public const string VIEW_PRODUCT_PERMISSION = "VIEW_PRODUCT_PERMISSION";


            public const string VARIANT_PERMISSION = "VARIANT_PERMISSION";
            public const string ADD_VARIANT_PERMISSION = "ADD_VARIANT_PERMISSION";
            public const string UPDATE_VARIANT_PERMISSION = "UPDATE_VARIANT_PERMISSION";
            public const string DELETE_VARIANT_PERMISSION = "DELETE_VARIANT_PERMISSION";
            public const string VIEW_VARIANT_PERMISSION = "VIEW_VARIANT_PERMISSION";

            public const string CATEGORY_PERMISSION = "CATEGORY_PERMISSION";
            public const string ADD_CATEGORY_PERMISSION = "ADD_CATEGORY_PERMISSION";
            public const string UPDATE_CATEGORY_PERMISSION = "UPDATE_CATEGORY_PERMISSION";
            public const string DELETE_CATEGORY_PERMISSION = "DELETE_CATEGORY_PERMISSION";
            public const string VIEW_CATEGORY_PERMISSION = "VIEW_CATEGORY_PERMISSION";

            public const string ORDER_PERMISSION = "ORDER_PERMISSION";
            public const string ADD_ORDER_PERMISSION = "ADD_ORDER_PERMISSION";
            public const string UPDATE_ORDER_PERMISSION = "UPDATE_ORDER_PERMISSION";
            public const string DELETE_ORDER_PERMISSION = "DELETE_ORDER_PERMISSION";
            public const string VIEW_ORDER_PERMISSION = "VIEW_ORDER_PERMISSION";

            public const string IMAGE_PERMISSION = "IMAGE_PERMISSION";
            public const string ADD_IMAGE_PERMISSION = "ADD_IMAGE_PERMISSION";
            public const string UPDATE_IMAGE_PERMISSION = "UPDATE_IMAGE_PERMISSION";
            public const string DELETE_IMAGE_PERMISSION = "DELETE_IMAGE_PERMISSION";
            public const string VIEW_IMAGE_PERMISSION = "VIEW_IMAGE_PERMISSION";

        }
    }
}
