// See https://aka.ms/new-console-template for more information
using LearnFunction;

Console.WriteLine("Hello, World!");
// tính s chữ nhật
var demo = new Demo();// tạo 1 đối tượng của class
var result = demo.CalculateSRec(5.5, 2.5);
var circleArea = demo.CalculateSCircle(10);

var sRec = demo.CalculateSRec1(5, 10, out double pResult, out double delta);

var onlySRec = demo.CalculateSRec1(10, 20, out _, out _);

var number = 10;
demo.ChangeValue(number);

var number1 = 15;
demo.ChangeValue1(ref number1);

const double pi = 3.14;

Console.ReadKey();