// See https://aka.ms/new-console-template for more information
using LearnArray;

Console.WriteLine("Hello, World!");
int[] numbers = new int[5];
numbers[0] = 10;
numbers[1] = 20;
numbers[2] = 30;
numbers[3] = 40;
numbers[4] = 100;

foreach (int number in numbers)
{
    if (number % 2 == 0)
    {
        Console.WriteLine(number);
    }

}

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 2 == 0)
    {
        Console.WriteLine(numbers[i]);
    }
}

//string[] fruits = { "apple", "orange", "lemon" };

//fruits[2] = "banana";

//foreach(string fruit in fruits)
//{
//    Console.WriteLine(fruit);
//}
// tạo 1 mảng number, lặp qua các phần tử của mảng sau đó in ra các số chẵn

//btvn


var demo = new demo();
Console.WriteLine("nhap tu tieng anh");
string engWord = Console.ReadLine();
var result = demo.LookUp(engWord);
Console.WriteLine(result);
Console.ReadKey();