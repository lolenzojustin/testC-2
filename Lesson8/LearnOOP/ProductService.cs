using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LearnOOP
{
    public class ProductService
    {
        private List<Product> products; // datamember Đây chỉ là Khai báo products chứ chưa khởi tạo
        // Khai báo một danh sách (list) tên là "products"
        // Danh sách này sẽ chứa các đối tượng có kiểu dữ liệu là "Product"
        // "private" nghĩa là chỉ sử dụng được trong class ProductService
        public ProductService() // hàm contrustor đây là khởi tạo danh sách rỗng products khi chạy ProductService
        {
            products = new List<Product>();
        }
        // Đây là constructor (hàm khởi tạo) của class ProductService
        // Hàm này sẽ tự động chạy khi tạo mới một đối tượng ProductService
        // Trong hàm này, ta gán "products" là một danh sách rỗng kiểu List<Product>
        // => tức là ban đầu, danh sách sản phẩm là trống, chưa có sản phẩm nào
        public void AddProduct(CreateProductViewModel model) //model là object còn CreateProductViewModel là kiểu dữ liệu
        {
            var product = new Product(model.Code, model.Name, model.Price, model.Quantity);
            products.Add(product);
        }
        public void UpdateProduct(UpdateProductViewModel model)// moder là object còn UpdateProductViewModel là kiểu dữ liệu
        {
            var product = ValidateProduct(model.Code);
            product.Name = model.Name;
            product.Price = model.Price;
            product.Quantity = model.Quantity;

        }
        public void DeleteProduct(string code)
        {
            var product = ValidateProduct(code);
            products.Remove(product);
        }
        private Product ValidateProduct(string code)
        {
            var product = products.FirstOrDefault(s => s.Code == code); //s => s.Code là tìm các Code trong products xem có Code trùng với code không
            if (product != null)
            {
                return product;
            }
            else
            {
                throw new Exception($"Product with code {code} is not found");
            }
        }
        public List<Product> Search(string keyWord)
        {
            var result = products.Where(
                s => s.Code.Contains(keyWord, StringComparison.OrdinalIgnoreCase)
                || s.Name.Contains(keyWord, StringComparison.OrdinalIgnoreCase)
            ).ToList();
            return result;
        }
    }
}
