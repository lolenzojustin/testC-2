using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LearnOOP
{
    public class ProductManager
    {
        //1 class có thế gồm 4 cái data member, property, constructor, method
        private ProductService _productService; // data member //khai báo biến data member //Tạo chỗ chứa cho một đối tượng xử lý sản phẩm
        //ProductService là kiểu dữ liệu còn _productService là tên biến
        public ProductManager() //hàm contructor //Khi ProductManager được tạo ra, constructor này chạy
        {
            _productService = new ProductService(); //Tạo đối tượng ProductService mới và gắn vào _productService để dùng trong suốt class
        }
        // hiểu là khi ProductManager chạy thì _productService chạy rùi ProductService chạy
        //Khi ProductManager được khởi tạo, thì nó tự động tạo một đối tượng ProductService và lưu vào biến _productService để dùng sau này.”
        public void Init() 
        {
            bool isContinue = true;
            while (isContinue) // vòng lặp while là vòng lặp vô hạn, khi nào isContinue = false thì dừng lại
            {
                Console.WriteLine("Choose your options");
                Console.WriteLine("1-Seach products");
                Console.WriteLine("2-Add products");
                Console.WriteLine("3-Update products");
                Console.WriteLine("4-Remove products");
                var option = Console.ReadLine();
                if (option == "1")
                {
                    HandeSearch();
                }
                else if (option == "2")
                {
                    HandeAdd();

                }
                else if (option == "3")
                {
                    HandeUpdate();

                }
                else if (option == "4")
                {
                    HandeRemove();
                }
                else
                {
                    Console.WriteLine("The option is not available");
                }
                Console.WriteLine("Do you want to continue y/n?");
                isContinue = Console.ReadLine().Equals("y", StringComparison.OrdinalIgnoreCase);
                //login là nếu nhập Y thì isContinue = true, còn nhập n thì isContinue = false
                // nếu nhập n thì vòng lặp while sẽ dừng lại do isContinue = false
            }
        }
        private void HandeSearch()
        {
            Console.WriteLine("Input the keyWord");
            var keyWord = Console.ReadLine();
            var result = _productService.Search(keyWord);
            foreach (var item in result)
            {
                item.Display();
            }
        }
        private void HandeAdd()
        {
            //mục tiêu khi HandeAdd gọi thì sẽ gọi tới _productService gọi tới hàm AddProduct ở ProductService nên cần với hàm CreateProductViewModel
            var model = new CreateProductViewModel();

            Console.WriteLine("Input product code");
            model.Code = Console.ReadLine();
            Console.WriteLine("Input product name");
            model.Name = Console.ReadLine();
            model.Price = ValidatePrice();
            model.Quantity = ValidateQuantity();
            _productService.AddProduct(model);
            Console.WriteLine("add product successfully");

        }
        private void HandeUpdate()
        {
            var model = new UpdateProductViewModel();

            Console.WriteLine("Input product code");
            model.Code = Console.ReadLine();
            Console.WriteLine("Input product name");
            model.Name = Console.ReadLine();
            model.Price = ValidatePrice();
            model.Quantity = ValidateQuantity();
            try
            {
                _productService.UpdateProduct(model);
                Console.WriteLine("add product successfully");
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }
        private void HandeRemove()
        {
            Console.WriteLine("Input product code");
            var code = Console.ReadLine();
            try
            {
                _productService.DeleteProduct(code);
                Console.WriteLine("add product successfully");
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }
        private decimal ValidatePrice(Func<decimal, bool> condition = null) //condition = null lúc đầu = null là để dùng ValidatePrice có thể truyền condition truyền hoặc ko cần truyền
        {
            Console.WriteLine("Input product price");
            var check = false;
            decimal price = 0;
            if (condition != null)
            {
                check = decimal.TryParse(Console.ReadLine(), out price) && condition(price);
            }
            else
            {
                check = decimal.TryParse(Console.ReadLine(), out price);
                //decimal.TryParse(...) là một hàm cố gắng chuyển chuỗi (string) sang kiểu decimal.
                //Nếu chuỗi hợp lệ, nó trả về true và gán giá trị đã chuyển đổi vào biến price.
                //Nếu không hợp lệ, trả về false, và price giữ nguyên.
                //price đóng vai trò là nơi lưu kết quả nếu chuyển đổi string sang decimal thành công
                //Từ khóa out cho phép TryParse gán giá trị vào price.
            }
            while (!check) // vòng lặp while sẽ chạy khi điều kiện bên trong là true tức là check = false
            {
                Console.WriteLine("Price is not correct, please re-input");
                if (condition != null)
                {
                    check = decimal.TryParse(Console.ReadLine(), out price) && condition(price);
                }
                else
                {
                    check = decimal.TryParse(Console.ReadLine(), out price);
                }
                //khi nhập đúng check sẽ bằng true và thoát khỏi vòng lặp while
            }
            return price;
        }
        private int ValidateQuantity(Func<int, bool> condition = null)
        {
            Console.WriteLine("Input product quantity");
            var check = false;
            int quantity = 0;
            if (condition != null)
            {
                check = int.TryParse(Console.ReadLine(), out quantity) && condition(quantity);
            }
            else
            {
                check = int.TryParse(Console.ReadLine(), out quantity);
            }
            while (!check)
            {
                Console.WriteLine("Price is not correct, please re-input");
                if (condition != null)
                {
                    check = int.TryParse(Console.ReadLine(), out quantity) && condition(quantity);
                }
                else
                {
                    check = int.TryParse(Console.ReadLine(), out quantity);
                }
            }
            return quantity;
        }
    }
}
