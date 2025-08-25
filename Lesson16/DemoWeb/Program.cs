using DemoWeb.Services; // Kết nối với dịch vụ trong DemoWeb

var builder = WebApplication.CreateBuilder(args);  // Tạo một builder cho ứng dụng web

// Add services to the container.
builder.Services.AddControllersWithViews(); // Đăng ký dịch vụ cho các controller và view
//builder.Services.AddTransient<IServiceA, ServiceA>();
//builder.Services.AddScoped<IServiceA, ServiceA>();
builder.Services.AddSingleton<IServiceA, ServiceA>();
// Đăng ký dịch vụ với DI container:
// AddTransient: Tạo một thể hiện mới mỗi khi dịch vụ được yêu cầu
// AddScoped: Tạo một thể hiện mới cho mỗi request
// AddSingleton: Dùng cùng một thể hiện duy nhất trong suốt vòng đời của ứng dụng
// Trong đoạn mã này, AddSingleton được sử dụng cho IServiceA và ServiceA.

var app = builder.Build(); // Xây dựng ứng dụng từ cấu hình

// Configure the HTTP request pipeline. // Cấu hình đường dẫn yêu cầu HTTP.
if (!app.Environment.IsDevelopment()) // Nếu không phải môi trường phát triển
{
    app.UseExceptionHandler("/Home/Error"); // Bật tính năng xử lý lỗi và chuyển hướng đến trang lỗi
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts(); // Thêm HTTP Strict Transport Security (HSTS) cho bảo mật
}

app.UseHttpsRedirection(); // Chuyển hướng các yêu cầu HTTP sang HTTPS
app.UseStaticFiles(); // Cung cấp các tệp tĩnh như hình ảnh, CSS, và JavaScript

app.UseRouting(); // Kích hoạt định tuyến cho ứng dụng

app.UseAuthorization(); // Thêm middleware xác thực quyền truy cập


// Định nghĩa các tuyến đường mặc định cho controller
app.MapControllerRoute( // Cấu hình tuyến đường mặc định với controller là "Home" và action là "Index"
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run(); // Chạy ứng dụng web, bắt đầu xử lý các yêu cầu HTTP
