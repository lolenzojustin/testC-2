// See https://aka.ms/new-console-template for more information
using System.Threading.Channels;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Hello, Vietnam!");
Console.WriteLine("Input your name:");

var name = Console.ReadLine();
Console.WriteLine("Input your age");
var age = Console.ReadLine();

Console.WriteLine("Input your address");
var address = Console.ReadLine();

Console.WriteLine($"your name: {name}, your age: {age}, your address: {address}");

Console.ReadKey();
