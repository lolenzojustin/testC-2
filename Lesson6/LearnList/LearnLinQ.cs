//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace LearnList
//{
//    internal class LearnLinQ
//    {
//        private List<int> _list = new List<int> { 1, 10, 15, 5, 87, 100, 67, 200 };
//        private List<int> _listbtvn = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 12, 15 };
//        //Tính tổng tất cả các số lẻ có trong _listbtvn
//        public void sumOddNumber()
//        {
//            var result = _listbtvn.Where(s => s % 2 != 0).Sum(s => s);
//            Print(result);
//        }

//        //Lấy ra từ list đã cho các số lớn hơn 3 và chia hết cho 3. Sau đó sắp xếp thep thứ tự tăng dần.
//        public void findNumberbtvn()
//        {
//            var result = _listbtvn.Where(s=>s >3).Where(s => s % 3 == 0).OrderBy(s=>s).ToList();
//            Print(result);
//        }
//        public void DemoWhere()
//        {
//            var result = _list.Where(s => s % 2 == 0).Where(s => s < 200).ToList();
//            Print(result);
//        }
//        private void Print(List<int> list)
//        {
//            foreach (var item in list)
//            {
//                Console.WriteLine(item);
//            }
//        }
//        public void DemoFirstLast()
//        {
//            var result = _list.FirstOrDefault(s => s % 3 == 0);
//            Print(result);
//        }
//        public void DemoSum()
//        {
//            //var result = _list.Average(s => s);
//            var result = _list.Find(s => s);
//            Print(result);
//        }
//        public void DemoOrder()
//        {
//            //var result = _list.OrderBy(s => s).ToList();
//            var result = _list.OrderBy(s => s).ToList();
//            Print(result);
//        }
//        public void DemoSelect()
//        {
//            var result = _list.Select(s => $"number: {s +2}").ToList();
//            Print(result);
//        }
//        public void DemoTakeSkip()
//        {
//            var result = _list.Skip(2).Take(3).ToList();
//            Print(result);
//        }
//        public void DemoAnyAll()
//        {
//            var result = _list.Any(s=> s%3==0);
//            return;
//        }
//        public void DemoContains()
//        {
//            var result = _list.Contains(2);
//            return;
//        }
//        private void PrintInfo(object obj)
//        {
//            if (obj == null)
//            {
//                Console.WriteLine("No info");
//            }
//            else if (obj is List<int> list)
//            {
//                foreach (var item in list)
//                {
//                    Console.WriteLine(item);
//                }
//            }
//            else if (obj is double doubleValue)
//            {
//                Console.WriteLine(doubleValue);
//            }
//            else if (obj is List<string> listString)
//            {
//                foreach (var item in listString)
//                {
//                    Console.WriteLine(item);
//                }
//            }
//            else
//            {
//                Console.WriteLine((int)obj);
//            }

//        }
//    }
//}
