using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OOP2
{
    public abstract class Student
    {
        //khi 1 class không muốn tạo method khởi tạo thì khai báo là abstract để class con kế thừa tự định nghĩa
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public double Math { get; set; }
        public double Lit { get; set; }
        public Student(string name, int age, string address, double math, double lit)
        {
            Name = name;
            Age = age;
            Address = address;
            Math = math;
            Lit = lit;
        }
        public Student()
        {

        }

        public virtual string GetInfo() // dùng vỉrtual để có thể ghi đè lại trong lớp con
        {
            return $"Name: {Name}, age:{Age}, address: {Address}, Math: {Math}, Lit: {Lit}";
        }
        //chỉ định nghĩa ra nhưng không triển khai để class con kế thừa triển khai
        public abstract double GetAvg();
    }
}