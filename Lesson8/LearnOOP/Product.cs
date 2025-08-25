using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnOOP
{
    public class Product
    {

        //Đây là các thuộc tính (properties) của class Product. Chúng dùng để lưu thông tin của đối tượng (như Code, Name, Price,Quantity....).
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Product(string code, string name, decimal price, int quantity)
        {
            //Đây là constructor (hàm khởi tạo). Nó nhận vào 4 tham số (parameters) và gán giá trị của các tham số này vào các thuộc tính của class bên trên
            Code = code;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public void Display()
        {
            Console.WriteLine($"Code: {Code}, Name: {Name}, Price: {Price}, Quantity: {Quantity}");
        }
        private List<Product> products = new List<Product>(); //Product là kiểu dữ liệu, products là tên biến

        // Thêm sản phẩm vào danh sách
        public void AddProduct(Product product)
        {
            products.Add(product);
        }


        // Xóa sản phẩm theo mã Code
        public bool RemoveProduct(string code) // hàm bool bắt buộc phải return về true hoặc false
        {
            var product = products.Find(n => n.Code == code);
            if (product != null)
            {
                products.Remove(product);
                return true;
            }
            return false;
        }

        // Hiển thị danh sách sản phẩm
        public void DisplayProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Danh sách sản phẩm trống!");
                return;
            }

            Console.WriteLine("Danh sách sản phẩm:");
            foreach (var product in products)
            {
                product.Display();
            }
        }
        public Product? SearchProduct(string keyword)
        {
            return products.Find(p => p.Code.Equals(keyword, StringComparison.OrdinalIgnoreCase) ||
                                      p.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
