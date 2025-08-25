using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnCondition
{
    internal class Demo
    {
        public string GetStudentResult(double score)
        {
            var result = "";
            if (score == 5)
            {
                result = "avg";
            }
            else if (score > 5)
            {
                result = "quite good";
            }
            else
            {
                result = "weak";
            }
            return result;
        }
        public double FindMax(double number1, double number2, double number3)
        {
            if (number1 >= number2 && number1 >= number3)
            {
                return number1;
            }
            else if (number3 >= number1 && number3 >= number2)
            {
                return number3;
            }
            else
            {
                return number2;
            }
        }
        // viết 1 hàm nhận vào 1 giá trị là năm => năm nhuận hay ko phải năm nhuận
        // nếu năm đó chia hết cho 100 và chia hết cho 400 thì là năm nhuận
        // nếu năm đó không chia hết cho 100 và chia hết cho 4 thì là năm nhuận
        public bool CheckLeapYear(int year)
        {
            if (year % 100 == 0)
            {
                if (year % 400 == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (year % 4 == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public bool CheckLeapYear2(int year)
        {
            if ((year % 100 == 0 && year % 400 == 0 ) || (year % 100 != 0 && year % 4== 0))
            {
                return true;
            }
            return false;
        }
        public bool CheckLeapYear3(int year)
        {
            return (year % 100 == 0 && year % 400 == 0) || (year % 100 != 0 && year % 4 == 0);
        }

        public bool CheckLeapYear4(int year)
            => (year % 100 == 0 && year % 400 == 0) || (year % 100 != 0 && year % 4 == 0);
       
    }
}
