using LearnGeneric.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnGeneric.Service.Products
{
    public class ProductService : BaseService<CreateProductViewModel, UpdateProductViewModel, Product, int>
    {
        private List<Product> products;
        public override void Add(CreateProductViewModel model)
        {
            throw new NotImplementedException();
        }

        public override void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public override List<Product> Search(string keyWord)
        {
            var info = CommonConstants.GetInfo(new Product()); //Đây là đúng cách gọi hàm tĩnh (static method).
            //new Product() Là cú pháp tạo một đối tượng mới từ class Product.
            // new Product() tương đương với Product product = new Product();
            // nhưng new Product() Tạo 1 object Product, nhưng không lưu vào biến
            // Product product = new Product()	Tạo 1 object Product, và lưu nó vào biến product
            throw new NotImplementedException();
        }

        public override void Update(UpdateProductViewModel model)
        {
            throw new NotImplementedException();
        }
        private Product ValidateProduct(int id)
        {
            var product = products.FirstOrDefault(s => s.Id == id);
            if (product != null)
            {
                return product;
            }
            else
            {
                throw new Exception(string.Format(CommonConstants.NotFoundMessage, "Product", id)); //string.Format là hàm dùng để chèn các giá trị vào chuỗi định dạng, theo đúng vị trí placeholder ({0}, {1}, ...) trong chuỗi gốc.
            }
        }

    }
}
