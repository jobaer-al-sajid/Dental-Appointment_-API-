using Dapper;
using DentalApi.Models;
using DentalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly Db _db;
        private readonly SlotService _slots;
        public DoctorsController(Db db, SlotService slots) { _db = db; _slots = slots; }

        private const string Sel = @"
            SELECT d.Id, d.UserId, u.FullName, u.Username, u.Phone, u.Email, u.IsActive,
                   d.Specialization, d.Qualification, d.Fee, d.AvailableFrom, d.AvailableTo,
                   d.SlotMinutes, d.Bio
            FROM Doctors d JOIN Users u ON u.Id = d.UserId ";

        // Public: shudhu active doctor
        [HttpGet]
        public async Task<IActionResult> GetActive()
        {
            using var c = _db.Conn();
            return Ok(await c.QueryAsync<DoctorInfo>(Sel + "WHERE u.IsActive = 1 ORDER BY u.FullName"));
        }

        // Admin: shob doctor
        [HttpGet("all"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            using var c = _db.Conn();
            return Ok(await c.QueryAsync<DoctorInfo>(Sel + "ORDER BY u.FullName"));
        }

        // Public: khali slot
        [HttpGet("{id:int}/slots")]
        public async Task<IActionResult> Slots(int id, DateTime date)
        {
            var free = await _slots.GetFreeSlots(id, date);
            if (free == null) return NotFound(new { message = "Doctor paoa jay ni" });
            return Ok(free.Select(t => t.ToString(@"hh\:mm")));
        }

        // Admin: doctor account khola
        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateDoctorDto d)
        {
            if (string.IsNullOrWhiteSpace(d.FullName) || string.IsNullOrWhiteSpace(d.Username)
                || (d.Password ?? "").Length < 6 || string.IsNullOrWhiteSpace(d.Specialization))
                return BadRequest(new { message = "Name, username, specialization ar minimum 6 char password lagbe" });

            if (!TimeSpan.TryParse(d.AvailableFrom, out var from) ||
                !TimeSpan.TryParse(d.AvailableTo, out var to) || from >= to || d.SlotMinutes <= 0)
                return BadRequest(new { message = "Shomoy ba slot minute thik nai" });

            using var c = _db.Conn();
            await c.OpenAsync();

            int exists = await c.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Users WHERE Username=@Username", new { d.Username });
            if (exists > 0) return Conflict(new { message = "Ei username age thekei ache" });

            using var tx = await c.BeginTransactionAsync();
            int uid = await c.ExecuteScalarAsync<int>(
                @"INSERT INTO Users (FullName, Username, PasswordHash, Role, Phone, Email)
                  VALUES (@FullName, @Username, @h, 'Doctor', @Phone, @Email);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new { d.FullName, d.Username, h = BCrypt.Net.BCrypt.HashPassword(d.Password), d.Phone, d.Email }, tx);

            await c.ExecuteAsync(
                @"INSERT INTO Doctors (UserId, Specialization, Qualification, Fee, AvailableFrom, AvailableTo, SlotMinutes, Bio)
                  VALUES (@uid, @Specialization, @Qualification, @Fee, @from, @to, @SlotMinutes, @Bio)",
                new { uid, d.Specialization, d.Qualification, d.Fee, from, to, d.SlotMinutes, d.Bio }, tx);

            await tx.CommitAsync();
            return Ok(new { message = "Doctor account toiri hoyeche" });
        }

        // Admin: doctor active/inactive
        [HttpPost("{id:int}/toggle"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> Toggle(int id)
        {
            using var c = _db.Conn();
            int rows = await c.ExecuteAsync(
                @"UPDATE u SET IsActive = CASE WHEN u.IsActive = 1 THEN 0 ELSE 1 END
                  FROM Users u JOIN Doctors d ON d.UserId = u.Id WHERE d.Id = @id", new { id });
            return rows == 0 ? NotFound() : Ok();
        }

        // Admin: doctor er password reset
        [HttpPost("{id:int}/reset-password"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(int id, ResetPasswordDto d)
        {
            if ((d.NewPassword ?? "").Length < 6)
                return BadRequest(new { message = "Minimum 6 character password dao" });

            using var c = _db.Conn();
            int rows = await c.ExecuteAsync(
                @"UPDATE u SET PasswordHash = @h
                  FROM Users u JOIN Doctors d ON d.UserId = u.Id WHERE d.Id = @id",
                new { h = BCrypt.Net.BCrypt.HashPassword(d.NewPassword), id });
            return rows == 0 ? NotFound() : Ok();
        }
    }
}