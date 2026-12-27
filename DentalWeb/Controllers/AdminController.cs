using DentalWeb.Models;
using DentalWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApiClient _api;
        public AdminController(ApiClient api) => _api = api;

        private IActionResult Done<T>(ApiResult<T> r, string okMsg, string action)
        {
            TempData[r.Ok ? "Success" : "Error"] = r.Ok ? okMsg : r.Message;
            return RedirectToAction(action);
        }

        public async Task<IActionResult> Index()
        {
            var r = await _api.Get<DashboardVm>("api/admin/dashboard");
            if (!r.Ok) TempData["Error"] = r.Message;
            return View(r.Data ?? new DashboardVm());
        }

        public async Task<IActionResult> Doctors()
        {
            var r = await _api.Get<List<DoctorVm>>("api/doctors/all");
            if (!r.Ok) TempData["Error"] = r.Message;
            return View(r.Data ?? new List<DoctorVm>());
        }

        [HttpGet] public IActionResult CreateDoctor() => View(new CreateDoctorVm());

        [HttpPost]
        public async Task<IActionResult> CreateDoctor(CreateDoctorVm vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var r = await _api.Post<object>("api/doctors", vm);
            if (!r.Ok)
            {
                ModelState.AddModelError("", r.Message!);
                return View(vm);
            }
            TempData["Success"] = "Doctor account toiri hoyeche. Username/password doctor ke dao.";
            return RedirectToAction(nameof(Doctors));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleDoctor(int id) =>
            Done(await _api.Post<object>($"api/doctors/{id}/toggle"), "Doctor status change hoyeche", nameof(Doctors));

        [HttpPost]
        public async Task<IActionResult> ResetPassword(int id, string newPassword) =>
            Done(await _api.Post<object>($"api/doctors/{id}/reset-password", new { newPassword }),
                 "Password reset hoyeche", nameof(Doctors));

        public async Task<IActionResult> Services()
        {
            var r = await _api.Get<List<ServiceVm>>("api/services/all");
            if (!r.Ok) TempData["Error"] = r.Message;
            return View(r.Data ?? new List<ServiceVm>());
        }

        [HttpPost]
        public async Task<IActionResult> SaveService(ServiceVm vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Naam ar price thik moto dao";
                return RedirectToAction(nameof(Services));
            }
            var r = vm.Id == 0
                ? await _api.Post<object>("api/services", vm)
                : await _api.Put<object>($"api/services/{vm.Id}", vm);
            return Done(r, "Service save hoyeche", nameof(Services));
        }

        public async Task<IActionResult> Appointments()
        {
            var r = await _api.Get<List<AppointmentVm>>("api/appointments");
            if (!r.Ok) TempData["Error"] = r.Message;
            return View(r.Data ?? new List<AppointmentVm>());
        }

        [HttpPost]
        public async Task<IActionResult> SetStatus(int id, string status) =>
            Done(await _api.Put<object>($"api/appointments/{id}/status", new { status }),
                 "Status update hoyeche", nameof(Appointments));

        public async Task<IActionResult> Patients()
        {
            var r = await _api.Get<List<PatientVm>>("api/admin/patients");
            if (!r.Ok) TempData["Error"] = r.Message;
            return View(r.Data ?? new List<PatientVm>());
        }
    }
}