using LearnGeneric.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnGeneric.Service
{
    //BaseService làm cái khung service cho các lớp con cụ thể ở đây là BlogService và ProductService
    // dùng abstract class để định nghĩa các hàm và thuộc tính mà các lớp con phải triển khai
    // Abstract class này định nghĩa các hàm và thuộc tính mà các lớp con phải triển khai
    public abstract class BaseService<TCreateVm, TUpdateVm, TEntity,TKey> where TEntity : BaseEntity<TKey> // TEntity là kiểu kế thừa của BaseEntity<TKey>
    {
        public abstract void Add(TCreateVm model);
        public abstract void Update(TUpdateVm model);
        public abstract List<TEntity> Search(string keyWord);
        public abstract void Delete(TKey id);
       
    }
}
