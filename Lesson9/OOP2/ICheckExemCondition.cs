using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2
{
    //Interface không chứa code thực thi (chỉ định nghĩa cái gì phải có, không nói làm như thế nào).
    //Interface giống như một bản hợp đồng: nếu class nào "ký hợp đồng", nó phải thực hiện tất cả những gì được khai trong đó.
    //Interface không thể khởi tạo đối tượng, chỉ có thể kế thừa.
    public interface ICheckExemCondition
    {
        bool IsTakeExem();
    }
}
