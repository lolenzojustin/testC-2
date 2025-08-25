using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Models
{
    public class Pagination<T> // Class Pagination<T> đại diện cho một phân trang của dữ liệu kiểu T.
    {
        public List<T> Data { get; set; } 
        public int Total { get; set; } 
    }
}
