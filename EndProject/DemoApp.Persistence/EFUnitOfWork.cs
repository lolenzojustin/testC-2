using DemoApp.Domain.Abstractions;
using Microsoft.EntityFrameworkCore.Storage;
//Lớp EFUnitOfWork.cs trong ứng dụng của bạn là một triển khai cụ thể của interface IUnitOfWork
//Nó thực hiện các phương thức như lưu trữ thay đổi, bắt đầu giao dịch, cam kết giao dịch và hoàn tác giao dịch khi làm việc với cơ sở dữ liệu thông qua Entity Framework Core.
//Các trường:

//_context: Lưu trữ một thể hiện của ApplicationDbContext, lớp quản lý kết nối và truy vấn cơ sở dữ liệu của ứng dụng.

//_transaction: Lưu trữ một đối tượng IDbContextTransaction, được sử dụng để quản lý giao dịch trong cơ sở dữ liệu.

//Các phương thức:

//SaveChangesAsync:

//Lưu tất cả các thay đổi được thực hiện trong cơ sở dữ liệu.

//Phương thức này gọi SaveChangesAsync trên _context, giúp ghi lại mọi thay đổi chưa được cam kết trong cơ sở dữ liệu.

//BeginTransactionAsync:

//Bắt đầu một giao dịch mới trong cơ sở dữ liệu. Phương thức này gọi BeginTransactionAsync trên _context.Database, cho phép bạn thực hiện các thao tác trong một giao dịch trước khi cam kết.

//CommitAsync:

//Cam kết giao dịch, nghĩa là các thay đổi trong giao dịch sẽ được ghi vào cơ sở dữ liệu.

//Sau khi cam kết, phương thức này gọi DisposeAsync trên giao dịch để giải phóng tài nguyên.

//RollbackAsync:

//Hoàn tác giao dịch, tức là tất cả các thay đổi trong giao dịch sẽ bị hủy bỏ.

//Sau khi hoàn tác, phương thức này cũng gọi DisposeAsync để giải phóng tài nguyên của giao dịch.
namespace DemoApp.Persistence
{
    public class EFUnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private  IDbContextTransaction _transaction;


        public EFUnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction =  await _context.Database.BeginTransactionAsync();
         
        }

        public async Task CommitAsync()
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
        }

        public async Task RollbackAsync()
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
