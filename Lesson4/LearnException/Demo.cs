using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace LearnException
{
    internal class Demo
    {
        public void InputStudent()
        {
            try
            {
                Console.WriteLine("Input the name");
                var name = Console.ReadLine();
                Console.WriteLine("Input the age");
                var age = int.Parse(Console.ReadLine());
                Console.WriteLine("Input the lit");
                var lit = double.Parse(Console.ReadLine());
                Console.WriteLine("Input the math");
                var math = double.Parse(Console.ReadLine());

                var avg = (math + lit) / 2;
                Console.WriteLine($"The name: {name}, age: {age}, average score: {avg}");
            }
            catch (Exception ex)
            {
                //throw ex;
                Console.WriteLine(ex.Message);
                Console.WriteLine("Something went wrong");
            }

        }

        public void InputStudent1()
        {
            Console.WriteLine("Input the name");
            var name = Console.ReadLine();
            Console.WriteLine("Input the age");
            var checkAge = int.TryParse(Console.ReadLine(), out int age);
            if (!checkAge)
            {
                Console.WriteLine("age is not correct");
                return;
            }
            Console.WriteLine("Input the lit");
            var checkLit = double.TryParse(Console.ReadLine(), out double lit);
            if (!checkAge)
            {
                Console.WriteLine("lit is not correct");
                return;
            }

            var checkMath = double.TryParse(Console.ReadLine(), out double math);
            if (!checkMath)
            {
                Console.WriteLine("math is not correct");
                return;
            }

            var avg = (math + lit) / 2;
            Console.WriteLine($"The name: {name}, age: {age}, average score: {avg}");

        }
    }
}
