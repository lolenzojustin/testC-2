using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace LearnLoop
{
    internal class Demo
    {
        public void PrintNumber()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }

        }
        public void PrintNumber(int number)
        {
            for (int i = 1; i <= number; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }

        public void PrintNumber1(int number)
        {
            var i = 0;
            while (i <= number)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
                i++;
            }
        }
        // nhap đến khi đúng thì thôi
        // nhập xong thì hỏi xem có muốn tiếp tục hay ko, nếu ok thì lại nhập bắt đầu tư tên
        public void InputStudent()
        {
            var isContinue = true;
            while (isContinue)
            {
                Console.WriteLine("Input the name");
                var name = Console.ReadLine();
                var age = ValidateInt("age");
                Func<double, bool> litCondition = number =>
                {
                    if (number >= 0 && number <= 10)
                    {
                        return true;
                    }
                    return false;
                };
                var lit = ValidateDouble("lit", litCondition);
                var math = ValidateDouble("math", s => s >= 0 && s <= 10);

                var avg = (math + lit) / 2;
                Console.WriteLine($"The name: {name}, age: {age}, average score: {avg}");
                Console.WriteLine("Do you want to continue? y/n");
                isContinue = Console.ReadLine() == "y";
            }

        }

        public double ValidateDouble(string field, Func<double, bool> condition = null)
        {
            Console.WriteLine($"Input the {field}");
            var check = double.TryParse(Console.ReadLine(), out double value);
            if (condition != null)
            {
                check = condition(value);
            }
            while (!check)
            {
                Console.WriteLine($"{field} is not correct,please re-input the {field}");
                check = double.TryParse(Console.ReadLine(), out value);
                if (condition != null)
                {
                    check = condition(value);
                }
            }
            return value;
        }



        public int ValidateInt(string field)
        {

            Console.WriteLine($"Input the {field}");
            var check = int.TryParse(Console.ReadLine(), out int value);
            while (!check)
            {
                Console.WriteLine($"{field} is not correct,please re-input the {field}");
                check = int.TryParse(Console.ReadLine(), out value);
            }
            return value;
        }

        public void DemoDoWhile()
        {
            int i = 5;
            do
            {
                Console.WriteLine(i);
                i++;
            } while (i < 5);
        }
    }
}
