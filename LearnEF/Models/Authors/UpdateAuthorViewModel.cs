using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnEF.Models.Authors
{
    public class UpdateAuthorViewModel
    {
        public Guid Id { get; set; } // coi Guid như 1 kiểu dữ liệu giống string,double nhưng nó // là 1 chuỗi ký tự dài hơn, nó có thể chứa 32 ký tự và được sử dụng để định danh duy nhất
        public string Name { get; set; }
    }
}
