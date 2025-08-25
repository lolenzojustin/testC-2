using System.ComponentModel.DataAnnotations;
//DomainEntity thì chứa các Entity chung
//Domain chứa những cái thằng chung còn các cái chi tiết do các thằng khác diễn giải chi tiết ra
//Lớp DomainEntity.cs trong ứng dụng của bạn là một lớp trừu tượng (abstract class) đại diện cho thực thể cơ sở của các đối tượng trong domain
//Lớp này định nghĩa một ID chung cho tất cả các thực thể trong hệ thống và có thể được kế thừa bởi các lớp thực thể cụ thể, như Product, Order, hoặc Category. Đây là một cách để áp dụng một cấu trúc chung cho các thực thể trong ứng dụng.

//TKey: Là một tham số kiểu (generic type) cho phép lớp này sử dụng bất kỳ kiểu dữ liệu nào cho ID của thực thể (chẳng hạn như Guid, int, v.v.). Điều này giúp cho lớp có thể linh hoạt trong việc sử dụng các kiểu khóa chính khác nhau trong hệ thống.

//Id: Là thuộc tính đại diện cho ID của thực thể, được đánh dấu với [Key], biểu thị rằng đây là khóa chính (primary key) trong cơ sở dữ liệu. Thuộc tính này sử dụng kiểu TKey, có thể là Guid, int, v.v., tùy theo yêu cầu của hệ thống.
namespace DemoApp.Domain.Abstractions

{
    public abstract class DomainEntity<TKey>
    {
        [Key]
        public TKey Id { get; set; }

    }
}
