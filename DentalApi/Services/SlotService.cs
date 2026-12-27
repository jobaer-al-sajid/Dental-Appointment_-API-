using Dapper;
using DentalApi.Models;

namespace DentalApi.Services
{
    public class SlotService
    {
        private readonly Db _db;
        public SlotService(Db db) => _db = db;

        // null = doctor nai ba inactive
        public async Task<List<TimeSpan>?> GetFreeSlots(int doctorId, DateTime date)
        {
            using var c = _db.Conn();
            var d = await c.QueryFirstOrDefaultAsync<DoctorTime>(
                @"SELECT d.AvailableFrom, d.AvailableTo, d.SlotMinutes
                  FROM Doctors d JOIN Users u ON u.Id = d.UserId
                  WHERE d.Id = @doctorId AND u.IsActive = 1", new { doctorId });
            if (d == null || d.SlotMinutes <= 0) return null;

            var booked = (await c.QueryAsync<TimeSpan>(
                @"SELECT StartTime FROM Appointments
                  WHERE DoctorId = @doctorId AND AppointmentDate = @date AND Status <> 'Cancelled'",
                new { doctorId, date = date.Date })).ToHashSet();

            var step = TimeSpan.FromMinutes(d.SlotMinutes);
            var list = new List<TimeSpan>();
            for (var t = d.AvailableFrom; t + step <= d.AvailableTo; t += step)
            {
                if (booked.Contains(t)) continue;
                if (date.Date == DateTime.Today && t <= DateTime.Now.TimeOfDay) continue;
                list.Add(t);
            }
            return list;
        }
    }
}