using DemoApp.Domain.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//HelperUtility.cs, có ba phương thức tĩnh được định nghĩa. Đây là các phương thức hữu ích khi xử lý HTTP request headers và chuyển đổi giữa các đối tượng JSON
//GetValueHeader<T>: Lấy giá trị từ headers trong HTTP request và chuyển đổi thành đối tượng JSON.

//SerializeObject<T>: Chuyển đổi đối tượng thành chuỗi JSON.

//DeserializeObject<T>: Chuyển đổi chuỗi JSON thành đối tượng.
namespace DemoApp.Domain.Utility
{
    public static class HelperUtility
    {
        public static T? GetValueHeader<T>(HttpRequest request, string key) where T : class
        {
            if (request.Headers.Any(x => x.Key == key))
            {

                request.Headers.TryGetValue(key, out StringValues valueHeader);

                string valueHeaderJson = valueHeader.FirstOrDefault() ?? String.Empty;

                if (!string.IsNullOrEmpty(valueHeaderJson))
                {
                    return JsonConvert.DeserializeObject<T>(valueHeaderJson);
                }
            }
            return default;
        }

        public static string SerializeObject<T>(T obj)
        {
            var result = JsonConvert.SerializeObject(obj);
            return result;
        }

        public static T DeserializeObject<T>(string jsonContent)
        {
            var result = JsonConvert.DeserializeObject<T>(jsonContent);
            return result;
        }
    }
}
