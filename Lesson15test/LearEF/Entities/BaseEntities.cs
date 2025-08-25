using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearEF.Entities
{
    //author và book đều là các thực thể trong hệ thống nên chúng ta sẽ tạo ra 1 lớp cha là BaseEntities để định hình các kiểu chung
    //Khi thay đổi thông tin database thì phải thay đôi trong C# Chứ không được thay đổi trong SQL sever. Vì thay C# mới đúng luồng
    public  abstract class BaseEntities <Tkey> //ko muốn kế thừa nên dùng abstract class,<Tkey> là kiểu dữ liệu tổng quát (generic) để có thể sử dụng với nhiều kiểu dữ liệu khác nhau như Guid, int, string, v.v.
    {
        public Tkey Id { get; set; } // Id là kiểu dữ liệu T, T có thể là Guid hoặc int
    }

}
