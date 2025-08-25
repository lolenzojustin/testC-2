namespace DemoWeb.Services // Định nghĩa namespace của dịch vụ trong ứng dụng
{
    public class ServiceA : IServiceA // Lớp ServiceA triển khai giao diện IServiceA
    {
        public ServiceA() // Constructor của lớp ServiceA
        {
            Id = Guid.NewGuid(); // Tạo một ID mới bằng GUID khi khởi tạo đối tượng ServiceA
        }
        public Guid Id { get; set; } // Thuộc tính Id kiểu Guid, có getter và setter
    }
}
