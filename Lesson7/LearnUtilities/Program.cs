// See https://aka.ms/new-console-template for more information
using System.Text;

Console.WriteLine("Hello, World!");
string str = "Hello, World!";
string replase = str.Replace("Hello", "Hi");
string str1 ="  Hello  ";
string str2 = "World";
int length = str.Length;
string result = string.Concat(str1,str2);
string strim = str1.Trim(); 
string str3 = "orange, apple, ele, banana";
string[] arr = str3.Split(',');
foreach (string item in arr)
{
    Console.WriteLine(item);
}
StringBuilder sb = new StringBuilder();
sb.Append("Hello");
sb.Append("World");
Console.WriteLine(sb);
DateTime dt = DateTime.Now;
DateTime Today = DateTime.Today;
string format = dt.ToString("dd/MM/yyyy");
string datestring = "2022-01-01";
DateTime date = DateTime.Parse(datestring);
Console.WriteLine(date);
Console.ReadLine();