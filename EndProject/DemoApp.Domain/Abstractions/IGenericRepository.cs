using System.Linq.Expressions;
//Lớp IGenericRepository.cs trong ứng dụng của bạn định nghĩa một interface cho các repository(kho lưu trữ) chung,
//cho phép thực hiện các thao tác CRUD (Create, Read, Update, Delete) trên các thực thể của hệ thống
//FindByIdAsync:

//Phương thức này nhận một ID và trả về thực thể tương ứng với ID đó từ cơ sở dữ liệu. Nó trả về một Task<T>, nghĩa là phương thức này là bất đồng bộ (asynchronous).

//FindSingleAsync:

//Phương thức này nhận một điều kiện (predicate) và trả về một thực thể duy nhất thỏa mãn điều kiện. Nó cũng là phương thức bất đồng bộ.

//FindAll:

//Phương thức này trả về tất cả các thực thể thỏa mãn điều kiện (predicate) và các thuộc tính bổ sung (includeProperties).

//Trả về một IQueryable<T>, cho phép thực hiện các thao tác truy vấn (query) thêm trước khi truy xuất dữ liệu từ cơ sở dữ liệu.

//Add:

//Phương thức này thêm một thực thể mới vào cơ sở dữ liệu.

//AddRange:

//Phương thức này thêm một danh sách các thực thể vào cơ sở dữ liệu.

//Update:

//Phương thức này cập nhật một thực thể đã có trong cơ sở dữ liệu.

//Remove:

//Phương thức này xóa một thực thể khỏi cơ sở dữ liệu.

//RemoveMultiple:

//Phương thức này xóa nhiều thực thể từ cơ sở dữ liệu, nhận một danh sách các thực thể cần xóa.
namespace DemoApp.Domain.Abstractions
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : class
    {
        Task<TEntity?> FindByIdAsync(TKey id, params Expression<Func<TEntity, object>>[] includeProperties);

        Task<TEntity?> FindSingleAsync(Expression<Func<TEntity, bool>>? predicate = null, params Expression<Func<TEntity, object>>[] includeProperties);

        IQueryable<TEntity> FindAll(Expression<Func<TEntity, bool>>? predicate = null, params Expression<Func<TEntity, object>>[] includeProperties);

        void Add(TEntity entity);
        void AddRange(List<TEntity> entities);

        void Update(TEntity entity);

        void Remove(TEntity entity);

        void RemoveMultiple(List<TEntity> entities);
    }
}
