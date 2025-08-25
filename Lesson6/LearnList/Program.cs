//// See https://aka.ms/new-console-template for more information
//using LearnList;
//using System.Xml.Linq;

////Console.WriteLine("Hello, World!");
//List<int> numbers = new List<int>();
//numbers.Add(1);
//numbers.Add(2);
//numbers.Add(3);
//numbers.Remove(3);

////var fruits = new List<string>() { "banana", "orange", "lemon" };
////var leght = fruits.Count;
////var fruitsElenment = fruits[0];
////foreach (var element in fruits)
////{
////    Console.WriteLine(element);
////}

//var demo = new Demo();
//var result = demo.LookUp1("abLE");

////hàm nhận 1 list kiểu int và trả ra 1 list các số lẻ từ list đó
//var listNumer1 = new List<int> { 5, 10, 15, 20, 23 };
//var result2 = demo.GetOldNumber(listNumer1);

//var result21 = listNumer1.GetOddNumber1(); //extension method


//// cho listNumer2
//var listNumer2 = new List<int> { 5, 10, 15, 20, 23 };
////có 3 cách dùng LinQ
////Cách 1: dùng luôn extension method Extension method ( where, FirstOrDefault,Sum,Select,Skip,Take,Contains..) 
//var result22 = listNumer2.Where(s => s % 2 != 0).ToList();  //demo cách dùng linQ

////Cách 2 cũng dùng luôn extension method nhưng điều kiện trong extension method thì viết thêm 
//Func<int, bool> check = s => s % 2 == 0;
//var result3 = listNumer2.Where(check).ToList();
//var result4 = listNumer2.T3hWhere(check).ToList();

////cách 3 viết 1 class chứa các hàm linq gọi là LearnLinQ
////gọi hàm này ra và sử dụng các hàm linq trong class LearnLinQ này
////var linq = new LearnLinQ(); // Khai báo một biến linq và khởi tạo đối tượng từ class LearnLinQ
////linq.DemoFirstLast();
////linq.DemoWhere(); //cách gọi hàm linq bằng dùng
//linq.findNumberbtvn(); //tính tổng tất cả các số lẻ trong list _listbtvn 
//Console.ReadKey();
