namespace DemoApp.Infrastructure;
//Lớp JwtOption chứa các cấu hình cần thiết để phát hành và xác minh JWT, bao gồm:

//Issuer: Tên của người phát hành token.

//Audience: Tên của đối tượng nhận token.

//SecretKey: Khóa bí mật dùng để ký và xác thực token.

//ExpireMin: Thời gian hết hạn của token tính bằng phút.
public class JwtOption
{
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public string SecretKey { get; set; }
    public int ExpireMin { get; set; }
}