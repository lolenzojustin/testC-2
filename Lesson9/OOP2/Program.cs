// See https://aka.ms/new-console-template for more information
using OOP2;

Console.WriteLine("Hello, World!");
var anna = new EnglishStudent("anna",17,"HN",6.5,5.5,8.3);
var loenzo = new HistoryStudent("loenzo", 16, "HCM", 3, 9.1, 6.3);
Console.WriteLine(anna.GetInfo());
Console.WriteLine(loenzo.GetInfo());
Console.WriteLine(anna.GetAvg());
Console.WriteLine(loenzo.GetAvg());

var eng1 = new EnglishStudent();
var eng2 = new EnglishStudent();
var his1 = new HistoryStudent();
var his2 = new HistoryStudent();

var students = new List<Student>() { anna, eng1, eng2, his1, his2, loenzo }; //tao ra 1 list chứa các student
// bình thường list chỉ có thể chứa các đối tượng cùng kiểu dữ liệu nhưng với kế thừa chỉ cần cùng lớp cha là cùng 1 list được

foreach (var item in students)
{
    if (item is EnglishStudent engStd) // nếu item là 1 đối tượng của lớp EnglishStudent thì ép kiểu về lớp EnglishStudent đặt tên là engStd cho item đó
    {
        Console.WriteLine($"Eng score: {engStd.Eng}");
    }
    if (item is HistoryStudent hisStd) // nếu item là 1 đối tượng của lớp HistoryStudent thì ép kiểu về lớp HistoryStudent đặt tên là hisStd cho item đó
    {
        Console.WriteLine($"Hís score: {hisStd.His}");
    }
}
Console.ReadKey();