using DemoApp.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
//Lớp GenericRepository.cs trong ứng dụng của bạn là một triển khai cụ thể của IGenericRepository
//thực hiện các thao tác CRUD (Create, Read, Update, Delete) cho các thực thể trong cơ sở dữ liệu. Lớp này sử dụng Entity Framework Core để tương tác với cơ sở dữ liệu.
//Trường _context:

//Lớp này giữ một thể hiện của ApplicationDbContext, là nơi thực hiện các thao tác truy vấn và thay đổi dữ liệu trong cơ sở dữ liệu.

//Phương thức Dispose:

//Phương thức này giải phóng tài nguyên bằng cách gọi phương thức Dispose của _context khi đối tượng GenericRepository không còn được sử dụng nữa.

//Phương thức FindAll:

//Phương thức này trả về tất cả các đối tượng thuộc một kiểu thực thể (TEntity) trong cơ sở dữ liệu.

//Nó có thể nhận thêm các tham số:

//predicate: Một điều kiện để lọc dữ liệu.

//includeProperties: Các thuộc tính cần bao gồm trong truy vấn, ví dụ như các quan hệ giữa các thực thể (ví dụ, quan hệ giữa Product và Category).

//Phương thức này xây dựng một truy vấn với các điều kiện từ các tham số được truyền vào và trả về một IQueryable<TEntity>.

//Phương thức FindByIdAsync:

//Phương thức này tìm kiếm một thực thể trong cơ sở dữ liệu theo ID.

//Nó cũng hỗ trợ việc bao gồm các thuộc tính khác thông qua tham số includeProperties.

//Phương thức này trả về một Task<T>, tức là bất đồng bộ (asynchronous).
namespace DemoApp.Persistence
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>, IDisposable
         where TEntity : DomainEntity<Guid>
    {

        private readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
            => _context = context;

        public void Dispose()
            => _context?.Dispose();

        public IQueryable<TEntity> FindAll(Expression<Func<TEntity, bool>>? predicate = null,
            params Expression<Func<TEntity, object>>[] includeProperties)
        {
            IQueryable<TEntity> items = _context.Set<TEntity>();
            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    items = items.Include(includeProperty);
                }
            }

            if (predicate is not null)
            {
                items = items.Where(predicate);
            }

            return items;
        }

        public async Task<TEntity?> FindByIdAsync(TKey id, params Expression<Func<TEntity, object>>[] includeProperties)
        {
            return await FindAll(s => s.Id.Equals(id), includeProperties).FirstOrDefaultAsync();
        }

        public async Task<TEntity?> FindSingleAsync(Expression<Func<TEntity, bool>>? predicate = null, params Expression<Func<TEntity, object>>[] includeProperties)
            => await FindAll(null, includeProperties).AsTracking().FirstOrDefaultAsync(predicate);

        public void Add(TEntity entity)
            => _context.Set<TEntity>().Add(entity);

        public void AddRange(List<TEntity> entities)
            => _context.Set<TEntity>().AddRange(entities);

        public void Remove(TEntity entity)
            => _context.Set<TEntity>().Remove(entity);

        public void RemoveMultiple(List<TEntity> entities)
            => _context.Set<TEntity>().RemoveRange(entities);

        public void Update(TEntity entity)
            => _context.Set<TEntity>().Update(entity);
    }
}
//Thư mục Enums trong ứng dụng của bạn chứa các lớp định nghĩa các kiểu dữ liệu liệt kê (enum).
//Các enum này thường được sử dụng để biểu diễn một tập hợp các giá trị cố định và có tên. Việc sử dụng enum giúp mã nguồn trở nên rõ ràng, dễ bảo trì và kiểm tra hơn, đồng thời giúp tránh được việc sử dụng các giá trị rỗng hoặc không hợp lệ.