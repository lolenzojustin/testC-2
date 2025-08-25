using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnOOP
{
    internal class Student
    {
        public Student() // hàm contructor
        {
            
        }
        public Student(string name, int age, string address)
        {
            Name = name;
            Age = age;
            Address = address;
        }
        public Student(string name, string address)
        {
            Name = name;
            Address = address;
            age = 11;
        }
        //private string name;

        // dùng property để truy cập vào private name
        //property là thuộc tính
        public string Name { get; set; } // property Name ko cần chỉnh sửa giá trị nên chỉ cần get và set

        private int age; // đây là Data member
        public int Age // Đây là property của Data member
        {
            get // get là lấy giá trị
            {
                return age;
            }
            set // set là gán giá trị
            {
                if(value >=11 && value <= 15)
                {
                    age = value;
                }
                else
                {
                    throw new Exception("Age is not correct");
                }
            }
            // gán giá trị từ set trước rồi mới lấy giá trị từ get
        }


        private string address;
        public string Address
        {
            get
            {
                return $"TPHN- {address}";
            }
            set
            {
                address = value;
            }
        }

        public void PrintInfo() // đây là hàm hay còn gọi là method
        {
            Console.WriteLine($"Hello student: name: {Name}, age: {Age}, address: {Address}");
        }
    }
}
