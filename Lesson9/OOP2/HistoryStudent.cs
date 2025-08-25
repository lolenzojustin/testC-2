using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2
{
    public class HistoryStudent : Student, IHasDateTime
    {
        
        public HistoryStudent(string name, int age, string address, double math, double lit, double his) : base(name, age, address, math, lit)
        {
            His = his;
        }
        public HistoryStudent()
        {

        }
        public double His { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, History: {His}";
        }
        public override double GetAvg()
        {
            return (Math + Lit + His * 3) / 5;
        }

    }
    
}
