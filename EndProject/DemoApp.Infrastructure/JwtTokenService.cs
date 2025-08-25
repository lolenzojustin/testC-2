using DemoApp.Domain.Abstractions.InfrastructureServices;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using DemoApp.Infrastructure;
//Lớp JwtTokenService:

//Lớp này triển khai IJwtTokenService và cung cấp chức năng tạo JWT (JSON Web Token). Nó sử dụng cấu hình từ JwtOption để tạo các token an toàn cho ứng dụng.
//_jwtOption được sử dụng để lấy các cấu hình từ JwtOption (bao gồm thông tin về Issuer, Audience, SecretKey, ExpireMin).
//secretKey: Khóa bí mật được lấy từ cấu hình JwtOption và được sử dụng để tạo đối tượng SymmetricSecurityKey cho việc ký JWT.

//signinCredentials: Cung cấp các thông tin cần thiết để ký JWT, bao gồm secretKey và thuật toán ký (HmacSha256).

//tokenOptions: Tạo ra đối tượng JwtSecurityToken, chứa thông tin như:

//issuer: Người phát hành token.

//audience: Người nhận token.

//claims: Các claim(dữ liệu bổ sung cho người dùng).

//expires: Thời gian hết hạn của token, tính từ thời điểm hiện tại.

//signingCredentials: Thông tin ký token.

//tokenString: Cuối cùng, JwtSecurityTokenHandler().WriteToken(tokenOptions) sẽ tạo ra một chuỗi JWT hợp lệ từ các tùy chọn trên.
namespace DemoApp.Infrastructure;

public class JwtTokenService : IJwtTokenService
{

    private readonly IOptions<JwtOption> _jwtOption;

    public JwtTokenService(IConfiguration configuration, IOptions<JwtOption> jwtOption)
    {
        _jwtOption = jwtOption;
    }
    public string GenerateAccessToken(IEnumerable<Claim> claims)
    {
        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOption.Value.SecretKey));
        var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var tokeOptions = new JwtSecurityToken(
            issuer: _jwtOption.Value.Issuer,
            audience: _jwtOption.Value.Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(_jwtOption.Value.ExpireMin),
            signingCredentials: signinCredentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
        return tokenString;
    }


}