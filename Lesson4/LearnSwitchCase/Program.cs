// See https://aka.ms/new-console-template for more information
using LearnSwitchCase;

Console.WriteLine("Hello, World!");
//viets hàm nhận vào mã status và trả ra message
// 200 => Ok, 401 => Unauthorize, 400 => bad request, 403 => forbiden, 500 => server error
var demo = new Demo ();
var msg = demo.GetMessage(401);
var days = demo.GetDaysOfMonth1(Month.February);
Console.ReadKey();