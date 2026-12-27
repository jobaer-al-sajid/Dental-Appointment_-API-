using Dapper;
using DentalApi.Models;
using DentalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly Db _db;
        public AdminController(Db db) => _db = db;

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            using var c = _db.Conn();
            var r = await c.QueryFirstAsync<DashboardInfo>(@"
                SELECT (SELECT COUNT(*) FROM Doctors) AS Doctors,
                       (SELECT COUNT(*) FROM Users WHERE Role='Patient') AS Patients,
                       (SELECT COUNT(*) FROM Appointments WHERE AppointmentDate = CAST(GETDATE() AS DATE)) AS Today,
                       (SELECT COUNT(*) FROM Appointments WHERE Status='Pending') AS Pending");
            return Ok(r);
        }

        [HttpGet("patients")]
        public async Task<IActionResult> Patients()
        {
            using var c = _db.Conn();
            return Ok(await c.QueryAsync<PatientInfo>(
                @"SELECT Id, FullName, Username, Phone, Email, IsActive, CreatedAt
                  FROM Users WHERE Role='Patient' ORDER BY Id DESC"));
        }
    }
}