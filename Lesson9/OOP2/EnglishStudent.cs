using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2
{
    // lớp con kế thừa lớp cha Student. chỉ kế thừa được 1 lớp cha nhưng có thể kế thừa interface
    public class EnglishStudent : Student, ICheckExemCondition,IHasDateTime // kế thừa interface tên là ICheckExemCondition
    {
        //cái :base thay thế cho toàn bộ các khai báo trong constructor của lớp cha
        // đưa chuột vào tên class ấn ctrl + . sẽ hiện ra các hàm khởi tạo của lớp cha rồi chọn generate constructor
        public EnglishStudent(string name, int age, string address, double math, double lit, double eng) : base(name, age, address, math, lit)
        {
            Eng = eng;
        }
        public EnglishStudent()
        {

        }

        public double Eng { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, English: {Eng}";
        }
        public override double GetAvg()
        {
            var avgScore = (Math + Lit + Eng * 2) / 4;
            return avgScore;
        }
        public bool IsTakeExem()
        {
            return Eng > 7;
        }
    }
}
