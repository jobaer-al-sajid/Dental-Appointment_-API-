using Dapper;
using DentalApi.Models;
using DentalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace DentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly Db _db;
        private readonly SlotService _slots;
        public AppointmentsController(Db db, SlotService slots) { _db = db; _slots = slots; }

        private const string Sel = @"
            SELECT a.Id, a.PatientId, p.FullName AS PatientName, p.Phone AS PatientPhone,
                   a.DoctorId, du.FullName AS DoctorName, s.Name AS ServiceName,
                   a.AppointmentDate, a.StartTime, a.Status, a.Notes, a.CreatedAt
            FROM Appointments a
            JOIN Users p     ON p.Id  = a.PatientId
            JOIN Doctors d   ON d.Id  = a.DoctorId
            JOIN Users du    ON du.Id = d.UserId
            JOIN Services s  ON s.Id  = a.ServiceId ";

        // Patient: booking
        [HttpPost, Authorize(Roles = "Patient")]
        public async Task<IActionResult> Book(BookDto b)
        {
            var date = b.Date.Date;
            if (date < DateTime.Today)
                return BadRequest(new { message = "Ager tarikh e booking hobe na" });
            if (!TimeSpan.TryParse(b.StartTime, out var t))
                return BadRequest(new { message = "Shomoy thik nai" });

            using var c = _db.Conn();
            int svc = await c.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Services WHERE Id=@ServiceId AND IsActive=1", new { b.ServiceId });
            if (svc == 0) return BadRequest(new { message = "Service paoa jay ni" });

            var free = await _slots.GetFreeSlots(b.DoctorId, date);
            if (free == null) return BadRequest(new { message = "Doctor paoa jay ni" });
            if (!free.Contains(t)) return Conflict(new { message = "Ei slot ar khali nai, onno slot nao" });

            try
            {
                int id = await c.ExecuteScalarAsync<int>(
                    @"INSERT INTO Appointments (PatientId, DoctorId, ServiceId, AppointmentDate, StartTime, Notes)
                      VALUES (@pid, @DoctorId, @ServiceId, @date, @t, @Notes);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new { pid = User.Uid(), b.DoctorId, b.ServiceId, date, t, b.Notes });
                return Ok(new { id });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new { message = "Ei slot ekhon-i onno keu niye nilo" });
            }
        }

        // Patient: nijer appointment
        [HttpGet("my"), Authorize(Roles = "Patient")]
        public async Task<IActionResult> My()
        {
            using var c = _db.Conn();
            return Ok(await c.QueryAsync<AppointmentInfo>(
                Sel + "WHERE a.PatientId=@uid ORDER BY a.AppointmentDate DESC, a.StartTime DESC",
                new { uid = User.Uid() }));
        }

        // Patient: cancel
        [HttpPost("{id:int}/cancel"), Authorize(Roles = "Patient")]
        public async Task<IActionResult> Cancel(int id)
        {
            using var c = _db.Conn();
            int rows = await c.ExecuteAsync(
                @"UPDATE Appointments SET Status='Cancelled'
                  WHERE Id=@id AND PatientId=@uid AND Status IN ('Pending','Confirmed')",
                new { id, uid = User.Uid() });
            return rows == 0 ? BadRequest(new { message = "Cancel kora jabe na" }) : Ok();
        }

        // Doctor: nijer appointment
        [HttpGet("doctor"), Authorize(Roles = "Doctor")]
        public async Task<IActionResult> ForDoctor()
        {
            using var c = _db.Conn();
            return Ok(await c.QueryAsync<AppointmentInfo>(
                Sel + "WHERE d.UserId=@uid ORDER BY a.AppointmentDate DESC, a.StartTime",
                new { uid = User.Uid() }));
        }

        // Admin: shob appointment
        [HttpGet, Authorize(Roles = "Admin")]
        public async Task<IActionResult> All()
        {
            using var c = _db.Conn();
            return Ok(await c.QueryAsync<AppointmentInfo>(
                Sel + "ORDER BY a.AppointmentDate DESC, a.StartTime"));
        }

        // Admin / Doctor: status change
        [HttpPut("{id:int}/status"), Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> SetStatus(int id, StatusDto s)
        {
            var allowed = new[] { "Pending", "Confirmed", "Completed", "Cancelled" };
            if (!allowed.Contains(s.Status)) return BadRequest(new { message = "Status thik nai" });

            using var c = _db.Conn();
            int rows;
            if (User.IsInRole("Doctor"))
                rows = await c.ExecuteAsync(
                    @"UPDATE a SET Status=@st FROM Appointments a
                      JOIN Doctors d ON d.Id = a.DoctorId
                      WHERE a.Id=@id AND d.UserId=@uid",
                    new { st = s.Status, id, uid = User.Uid() });
            else
                rows = await c.ExecuteAsync("UPDATE Appointments SET Status=@st WHERE Id=@id",
                    new { st = s.Status, id });

            return rows == 0 ? NotFound() : Ok();
        }
    }
}