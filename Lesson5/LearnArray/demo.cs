using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnArray
{
    internal class demo
    {
        //data member
        string[] engs = { "table", "chair", "pen", "book", "apple", "available" };
        string[] vns = { "bàn", "ghế", "bút", "sách", "quả táo", "có sẵn" };

        // hàm
        public string LookUp(string eng)
        {
            for (int i = 0; i < engs.Length; i++)
            {
                if (engs[i].Equals(eng, StringComparison.OrdinalIgnoreCase))
                {
                    return vns[i];
                }
            }
            return "Không tìm thấy";
        }
    }
}
