using Dapper;
using DentalApi.Models;
using DentalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly Db _db;
        private readonly TokenService _tk;
        public AuthController(Db db, TokenService tk) { _db = db; _tk = tk; }

        // Patient signup
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto d)
        {
            if (string.IsNullOrWhiteSpace(d.FullName) || string.IsNullOrWhiteSpace(d.Username)
                || (d.Password ?? "").Length < 6)
                return BadRequest(new { message = "Name, username ar minimum 6 character password dite hobe" });

            using var c = _db.Conn();
            int exists = await c.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Users WHERE Username=@Username", new { d.Username });
            if (exists > 0) return Conflict(new { message = "Ei username age thekei ache" });

            await c.ExecuteAsync(
                @"INSERT INTO Users (FullName, Username, PasswordHash, Role, Phone, Email)
                  VALUES (@FullName, @Username, @h, 'Patient', @Phone, @Email)",
                new { d.FullName, d.Username, h = BCrypt.Net.BCrypt.HashPassword(d.Password), d.Phone, d.Email });

            return Ok(new { message = "Account toiri hoyeche" });
        }

        // Login (Admin / Doctor / Patient shobar jonno)
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto d)
        {
            using var c = _db.Conn();
            var u = await c.QueryFirstOrDefaultAsync<UserRow>(
                "SELECT Id, FullName, Username, PasswordHash, Role, IsActive FROM Users WHERE Username=@Username",
                new { d.Username });

            if (u == null || !BCrypt.Net.BCrypt.Verify(d.Password ?? "", u.PasswordHash))
                return Unauthorized(new { message = "Username ba password vul" });
            if (!u.IsActive)
                return Unauthorized(new { message = "Ei account bondho ache. Admin er sathe jogajog koro" });

            return Ok(new { token = _tk.Create(u), role = u.Role, fullName = u.FullName, userId = u.Id });
        }

        [HttpPost("change-password"), Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto d)
        {
            if ((d.NewPassword ?? "").Length < 6)
                return BadRequest(new { message = "Notun password minimum 6 character" });

            using var c = _db.Conn();
            var hash = await c.QueryFirstOrDefaultAsync<string>(
                "SELECT PasswordHash FROM Users WHERE Id=@id", new { id = User.Uid() });
            if (hash == null || !BCrypt.Net.BCrypt.Verify(d.OldPassword ?? "", hash))
                return BadRequest(new { message = "Purono password vul" });

            await c.ExecuteAsync("UPDATE Users SET PasswordHash=@h WHERE Id=@id",
                new { h = BCrypt.Net.BCrypt.HashPassword(d.NewPassword), id = User.Uid() });
            return Ok(new { message = "Password change hoyeche" });
        }
    }
}