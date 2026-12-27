using System.Data.SqlClient;
using Dapper;

namespace DentalApi.Services
{
    public class DbInitializer
    {
        private readonly IConfiguration _cfg;
        public DbInitializer(IConfiguration cfg) => _cfg = cfg;

        public void Initialize()
        {
            var connStr = _cfg.GetConnectionString("Default")!;
            var builder = new SqlConnectionStringBuilder(connStr);
            var dbName = builder.InitialCatalog;

            // 1) Database na thakle master theke create koro
            builder.InitialCatalog = "master";
            using (var master = new SqlConnection(builder.ConnectionString))
            {
                master.Open();
                int? exists = master.ExecuteScalar<int?>("SELECT DB_ID(@n)", new { n = dbName });
                if (exists == null)
                    master.Execute($"CREATE DATABASE [{dbName}]");
            }

            // 2) Table gulo na thakle create koro
            using var conn = new SqlConnection(connStr);
            conn.Open();

            conn.Execute(@"
IF OBJECT_ID('dbo.Users','U') IS NULL
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    Role         NVARCHAR(20)  NOT NULL,
    Phone        NVARCHAR(20)  NULL,
    Email        NVARCHAR(100) NULL,
    IsActive     BIT NOT NULL DEFAULT 1,
    CreatedAt    DATETIME NOT NULL DEFAULT GETDATE()
);

IF OBJECT_ID('dbo.Doctors','U') IS NULL
CREATE TABLE dbo.Doctors (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    UserId         INT NOT NULL UNIQUE REFERENCES dbo.Users(Id),
    Specialization NVARCHAR(100) NOT NULL,
    Qualification  NVARCHAR(200) NULL,
    Fee            DECIMAL(10,2) NOT NULL DEFAULT 0,
    AvailableFrom  TIME NOT NULL DEFAULT '10:00',
    AvailableTo    TIME NOT NULL DEFAULT '17:00',
    SlotMinutes    INT  NOT NULL DEFAULT 30,
    Bio            NVARCHAR(500) NULL
);

IF OBJECT_ID('dbo.Services','U') IS NULL
CREATE TABLE dbo.Services (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,
    Price       DECIMAL(10,2) NOT NULL DEFAULT 0,
    IsActive    BIT NOT NULL DEFAULT 1
);

IF OBJECT_ID('dbo.Appointments','U') IS NULL
CREATE TABLE dbo.Appointments (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    PatientId       INT NOT NULL REFERENCES dbo.Users(Id),
    DoctorId        INT NOT NULL REFERENCES dbo.Doctors(Id),
    ServiceId       INT NOT NULL REFERENCES dbo.Services(Id),
    AppointmentDate DATE NOT NULL,
    StartTime       TIME NOT NULL,
    Status          NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    Notes           NVARCHAR(300) NULL,
    CreatedAt       DATETIME NOT NULL DEFAULT GETDATE()
);

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'UX_Appt_Slot' AND object_id = OBJECT_ID('dbo.Appointments'))
CREATE UNIQUE INDEX UX_Appt_Slot
ON dbo.Appointments (DoctorId, AppointmentDate, StartTime)
WHERE Status <> 'Cancelled';
");

            // 3) Service seed
            int svc = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM dbo.Services");
            if (svc == 0)
            {
                conn.Execute(@"
INSERT INTO dbo.Services (Name, Description, Price) VALUES
(N'Dental Checkup',   N'Daat er shompurno poriksha', 500),
(N'Teeth Cleaning',   N'Scaling ar polishing', 1200),
(N'Teeth Whitening',  N'Daat sada korar treatment', 5000),
(N'Root Canal (RCT)', N'Daat er nerve treatment', 6000),
(N'Tooth Extraction', N'Daat tola', 1000),
(N'Braces / Orthodontics', N'Daat sojan kora', 30000);");
            }

            // 4) Admin seed
            int admin = conn.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Admin'");
            if (admin == 0)
            {
                conn.Execute(
                    @"INSERT INTO dbo.Users (FullName, Username, PasswordHash, Role)
                      VALUES (@n, @u, @p, 'Admin')",
                    new
                    {
                        n = "Super Admin",
                        u = "admin",
                        p = BCrypt.Net.BCrypt.HashPassword("Admin@123")
                    });
            }
        }
    }
}