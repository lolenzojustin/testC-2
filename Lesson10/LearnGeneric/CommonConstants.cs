using LearnGeneric.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnGeneric
{
    public static class CommonConstants //static giống abstract class, nên không thể khởi tạo đối tượng ( dùng var...)
    {
        public const string NotFoundMessage = "{0} with id {1} is not found";

        public static string GetInfo(Product product)
        {
            return $"name: {product.Name}, price: {product.Price}";
        }
    }
}
