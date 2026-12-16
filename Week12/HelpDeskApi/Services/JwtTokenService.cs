
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HelpDeskApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace HelpDeskApi.Services;

public class JwtTokenService(
    IConfiguration configuration,
    UserManager<ApplicationUser> userManager)
{
    public async Task<(string AccessToken, DateTime ExpiresAtUtc)>
        CreateAsync(ApplicationUser user)
    {
        // 1. Kullanıcının rollerini getir.
        var roles = await userManager.GetRolesAsync(user);

        // 2. JWT ayarlarını yapılandırmadan oku.
        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];
        var key = configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(issuer) ||
            string.IsNullOrWhiteSpace(audience) ||
            string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException(
                "JWT yapılandırması eksik. Issuer, Audience ve Key gereklidir.");
        }

        var keyBytes = Encoding.UTF8.GetBytes(key);

        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key en az 32 byte uzunluğunda olmalıdır.");
        }

        // 3. İmzalama anahtarını oluştur.
        SymmetricSecurityKey securityKey = new(keyBytes);

        SigningCredentials credentials = new(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        // 4. Kullanıcı Claims bilgilerini oluştur.
        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty)
        ];

        claims.AddRange(
            roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // 5. Token süresini yapılandırmadan oku.
        var expiryMinutes =
            configuration.GetValue<int>("Jwt:ExpiryMinutes", 120);

        if (expiryMinutes <= 0)
        {
            throw new InvalidOperationException(
                "Jwt:ExpiryMinutes sıfırdan büyük olmalıdır.");
        }

        DateTime expiresAtUtc =
            DateTime.UtcNow.AddMinutes(expiryMinutes);

        // 6. JWT oluştur.
        JwtSecurityToken token = new(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials
        );

        // 7. JWT nesnesini string token'a dönüştür.
        string accessToken =
            new JwtSecurityTokenHandler().WriteToken(token);

        return (accessToken, expiresAtUtc);
    }
}
