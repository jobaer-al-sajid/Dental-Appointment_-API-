using System.ComponentModel.DataAnnotations;

namespace DentalWeb.Models
{
    public class LoginResult
    {
        public string Token { get; set; } = "";
        public string Role { get; set; } = "";
        public string FullName { get; set; } = "";
        public int UserId { get; set; }
    }

    public class DoctorVm
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public string Specialization { get; set; } = "";
        public string? Qualification { get; set; }
        public decimal Fee { get; set; }
        public TimeSpan AvailableFrom { get; set; }
        public TimeSpan AvailableTo { get; set; }
        public int SlotMinutes { get; set; }
        public string? Bio { get; set; }
    }

    public class ServiceVm
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Naam dao")] public string Name { get; set; } = "";
        public string? Description { get; set; }
        [Range(0, 1000000)] public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class AppointmentVm
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = "";
        public string? PatientPhone { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = "";
        public string ServiceName { get; set; } = "";
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public string Status { get; set; } = "";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PatientVm
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DashboardVm
    {
        public int Doctors { get; set; }
        public int Patients { get; set; }
        public int Today { get; set; }
        public int Pending { get; set; }
    }

    public class HomeVm
    {
        public List<DoctorVm> Doctors { get; set; } = new();
        public List<ServiceVm> Services { get; set; } = new();
    }

    public class LoginVm
    {
        [Required(ErrorMessage = "Username dao")] public string Username { get; set; } = "";
        [Required(ErrorMessage = "Password dao"), DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }

    public class RegisterVm
    {
        [Required(ErrorMessage = "Naam dao"), Display(Name = "Full Name")]
        public string FullName { get; set; } = "";

        [Required, StringLength(50, MinimumLength = 4, ErrorMessage = "Username 4-50 character")]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "Phone dao")] public string Phone { get; set; } = "";
        [EmailAddress] public string? Email { get; set; }

        [Required, MinLength(6, ErrorMessage = "Minimum 6 character"), DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Compare("Password", ErrorMessage = "Password mile ni"), DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = "";
    }

    public class ChangePasswordVm
    {
        [Required, DataType(DataType.Password), Display(Name = "Purono Password")]
        public string OldPassword { get; set; } = "";

        [Required, MinLength(6), DataType(DataType.Password), Display(Name = "Notun Password")]
        public string NewPassword { get; set; } = "";

        [Compare("NewPassword", ErrorMessage = "Password mile ni"), DataType(DataType.Password)]
        [Display(Name = "Confirm")]
        public string Confirm { get; set; } = "";
    }

    public class CreateDoctorVm
    {
        [Required, Display(Name = "Full Name")] public string FullName { get; set; } = "";
        [Required] public string Username { get; set; } = "";
        [Required, MinLength(6), DataType(DataType.Password)] public string Password { get; set; } = "";
        public string? Phone { get; set; }
        [EmailAddress] public string? Email { get; set; }
        [Required] public string Specialization { get; set; } = "";
        public string? Qualification { get; set; }
        [Range(0, 100000)] public decimal Fee { get; set; }
        [Required, Display(Name = "Available From")] public string AvailableFrom { get; set; } = "10:00";
        [Required, Display(Name = "Available To")] public string AvailableTo { get; set; } = "17:00";
        [Range(10, 120), Display(Name = "Slot (minute)")] public int SlotMinutes { get; set; } = 30;
        public string? Bio { get; set; }
    }

    public class BookVm
    {
        [Range(1, int.MaxValue, ErrorMessage = "Doctor select koro")] public int DoctorId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Service select koro")] public int ServiceId { get; set; }
        [Required] public DateTime Date { get; set; } = DateTime.Today;
        [Required(ErrorMessage = "Ekta slot select koro")] public string StartTime { get; set; } = "";
        public string? Notes { get; set; }
    }
}