// See https://aka.ms/new-console-template for more information
using LearnCondition;

Console.WriteLine("Hello, World!");
// viết hàm xác định học lực của học sinh dựa vào điêmt
//=5 => tb
//>5 => khá
//<5 yếu
var demo = new Demo();
var result = demo.GetStudentResult(5);

var check = demo.CheckLeapYear(2020);
Console.ReadKey();