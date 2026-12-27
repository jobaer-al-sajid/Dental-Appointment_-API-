using DentalWeb.Models;
using DentalWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalWeb.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly ApiClient _api;
        public DoctorController(ApiClient api) => _api = api;

        public async Task<IActionResult> Index()
        {
            var r = await _api.Get<List<AppointmentVm>>("api/appointments/doctor");
            if (!r.Ok) TempData["Error"] = r.Message;
            return View(r.Data ?? new List<AppointmentVm>());
        }

        [HttpPost]
        public async Task<IActionResult> SetStatus(int id, string status)
        {
            var r = await _api.Put<object>($"api/appointments/{id}/status", new { status });
            TempData[r.Ok ? "Success" : "Error"] = r.Ok ? "Status update hoyeche" : r.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}