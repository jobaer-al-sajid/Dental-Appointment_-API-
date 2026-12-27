namespace DentalApi.Models
{
    // ---------- DB rows / output ----------
    public class UserRow
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class DoctorInfo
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

    public class DoctorTime
    {
        public TimeSpan AvailableFrom { get; set; }
        public TimeSpan AvailableTo { get; set; }
        public int SlotMinutes { get; set; }
    }

    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }

    public class AppointmentInfo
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

    public class PatientInfo
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DashboardInfo
    {
        public int Doctors { get; set; }
        public int Patients { get; set; }
        public int Today { get; set; }
        public int Pending { get; set; }
    }

    // ---------- Input DTO ----------
    public record LoginDto(string Username, string Password);
    public record RegisterDto(string FullName, string Username, string Password, string? Phone, string? Email);
    public record ChangePasswordDto(string OldPassword, string NewPassword);
    public record ResetPasswordDto(string NewPassword);
    public record CreateDoctorDto(string FullName, string Username, string Password, string? Phone, string? Email,
        string Specialization, string? Qualification, decimal Fee,
        string AvailableFrom, string AvailableTo, int SlotMinutes, string? Bio);
    public record BookDto(int DoctorId, int ServiceId, DateTime Date, string StartTime, string? Notes);
    public record StatusDto(string Status);
}