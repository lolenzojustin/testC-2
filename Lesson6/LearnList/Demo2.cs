//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace LearnList
//{
//    public static  class Demo2
//    {
//        public static List<int> GetOddNumber1(this List<int> numbers)
//        {
//            var result = new List<int>();
//            foreach (var item in numbers)
//            {
//                if (item % 2 != 0)
//                {
//                    result.Add(item);
//                }
//            }
//            return result;
//        }
//        public static List<int> T3hWhere(this List<int> numbers, Func<int, bool> check)
//        {
//            var result = new List<int>();
//            foreach (var item in numbers)
//            {
//                if (check(item))
//                {
//                    result.Add(item);
//                }
//            }
//            return result;
//        }
//    }
//}
