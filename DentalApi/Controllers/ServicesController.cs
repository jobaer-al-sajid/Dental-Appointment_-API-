using Dapper;
using DentalApi.Models;
using DentalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly Db _db;
        public ServicesController(Db db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetActive()
        {
            using var c = _db.Conn();
            return Ok(await c.QueryAsync<Service>("SELECT * FROM Services WHERE IsActive=1 ORDER BY Name"));
        }

        [HttpGet("all"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            using var c = _db.Conn();
            return Ok(await c.QueryAsync<Service>("SELECT * FROM Services ORDER BY Name"));
        }

        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Service s)
        {
            if (string.IsNullOrWhiteSpace(s.Name)) return BadRequest(new { message = "Service er naam dao" });
            using var c = _db.Conn();
            await c.ExecuteAsync(
                "INSERT INTO Services (Name, Description, Price, IsActive) VALUES (@Name, @Description, @Price, 1)", s);
            return Ok();
        }

        [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, Service s)
        {
            using var c = _db.Conn();
            int rows = await c.ExecuteAsync(
                @"UPDATE Services SET Name=@Name, Description=@Description, Price=@Price, IsActive=@IsActive
                  WHERE Id=@id", new { s.Name, s.Description, s.Price, s.IsActive, id });
            return rows == 0 ? NotFound() : Ok();
        }
    }
}