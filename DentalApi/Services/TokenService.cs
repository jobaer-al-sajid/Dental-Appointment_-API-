using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DentalApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace DentalApi.Services
{
    public class TokenService
    {
        private readonly IConfiguration _cfg;
        public TokenService(IConfiguration cfg) => _cfg = cfg;

        public string Create(UserRow u)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
            var claims = new[]
            {
                new Claim("uid", u.Id.ToString()),
                new Claim("name", u.FullName),
                new Claim("role", u.Role)
            };
            var token = new JwtSecurityToken(
                _cfg["Jwt:Issuer"], _cfg["Jwt:Audience"], claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public static class UserExt
    {
        public static int Uid(this ClaimsPrincipal u) => int.Parse(u.FindFirst("uid")!.Value);
    }
}