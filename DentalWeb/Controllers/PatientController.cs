using DentalWeb.Models;
using DentalWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalWeb.Controllers
{
    [Authorize(Roles = "Patient")]
    public class PatientController : Controller
    {
        private readonly ApiClient _api;
        public PatientController(ApiClient api) => _api = api;

        private async Task LoadLists()
        {
            ViewBag.Doctors = (await _api.Get<List<DoctorVm>>("api/doctors")).Data ?? new();
            ViewBag.Services = (await _api.Get<List<ServiceVm>>("api/services")).Data ?? new();
        }

        [HttpGet]
        public async Task<IActionResult> Book(int? doctorId)
        {
            await LoadLists();
            return View(new BookVm { DoctorId = doctorId ?? 0, Date = DateTime.Today });
        }

        [HttpPost]
        public async Task<IActionResult> Book(BookVm vm)
        {
            if (ModelState.IsValid)
            {
                var r = await _api.Post<object>("api/appointments", new
                {
                    vm.DoctorId,
                    vm.ServiceId,
                    Date = vm.Date.ToString("yyyy-MM-dd"),
                    vm.StartTime,
                    vm.Notes
                });
                if (r.Ok)
                {
                    TempData["Success"] = "Appointment request pathano hoyeche. Clinic confirm korbe.";
                    return RedirectToAction(nameof(MyAppointments));
                }
                ModelState.AddModelError("", r.Message!);
            }
            await LoadLists();
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Slots(int doctorId, DateTime date)
        {
            var r = await _api.Get<List<string>>($"api/doctors/{doctorId}/slots?date={date:yyyy-MM-dd}");
            return Json(r.Ok ? r.Data : new List<string>());
        }

        public async Task<IActionResult> MyAppointments()
        {
            var r = await _api.Get<List<AppointmentVm>>("api/appointments/my");
            if (!r.Ok) TempData["Error"] = r.Message;
            return View(r.Data ?? new List<AppointmentVm>());
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var r = await _api.Post<object>($"api/appointments/{id}/cancel");
            TempData[r.Ok ? "Success" : "Error"] = r.Ok ? "Appointment cancel hoyeche" : r.Message;
            return RedirectToAction(nameof(MyAppointments));
        }
    }
}