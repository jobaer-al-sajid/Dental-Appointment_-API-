using System.Diagnostics;
using DentalWeb.Models;
using DentalWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace DentalWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiClient _api;
        public HomeController(ApiClient api) => _api = api;

        public async Task<IActionResult> Index()
        {
            var d = await _api.Get<List<DoctorVm>>("api/doctors");
            var s = await _api.Get<List<ServiceVm>>("api/services");
            ViewBag.Error = !d.Ok ? d.Message : (!s.Ok ? s.Message : null);
            return View(new HomeVm { Doctors = d.Data ?? new(), Services = s.Data ?? new() });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}