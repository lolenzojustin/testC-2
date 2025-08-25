using System;
using System.Runtime.InteropServices;

namespace DemoApp.Domain.Abstractions
//Lớp IUnitOfWork.cs trong ứng dụng của bạn định nghĩa một interface cho mẫu thiết kế Unit of Work
//giúp quản lý các giao dịch và đảm bảo rằng các thay đổi dữ liệu được lưu lại trong cơ sở dữ liệu theo cách nhất quán.Đây là một mẫu thiết kế quan trọng trong các ứng dụng quản lý cơ sở dữ liệu, đặc biệt khi làm việc với các thao tác CRUD phức tạp.
//SaveChangesAsync:

//Phương thức này lưu lại tất cả các thay đổi đối với cơ sở dữ liệu trong một giao dịch.Nó là bất đồng bộ (asynchronous), trả về một Task.

//BeginTransactionAsync:

//Phương thức này bắt đầu một giao dịch mới.Khi giao dịch được bắt đầu, các thay đổi sẽ không được ghi vào cơ sở dữ liệu cho đến khi giao dịch được cam kết (commit).

//CommitAsync:

//Phương thức này cam kết các thay đổi trong giao dịch, tức là tất cả các thay đổi sẽ được ghi vào cơ sở dữ liệu.

//RollbackAsync:

//Phương thức này hoàn tác (rollback) các thay đổi đã thực hiện trong giao dịch nếu có lỗi hoặc quyết định không lưu các thay đổi.
{
    public interface IUnitOfWork : IDisposable
    {

        Task SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
