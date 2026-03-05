using MediBook.Data;
using MediBook.Models;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Services
{
    public class AppointmentService
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        // שעות עבודה אפשריות
        public static readonly List<string> AllTimeSlots = new()
        {
            "08:00","08:30","09:00","09:30","10:00","10:30",
            "11:00","11:30","12:00","12:30","13:00","13:30",
            "14:00","14:30","15:00","15:30"
        };

        private readonly NotificationService _notif;

        public AppointmentService(IDbContextFactory<AppDbContext> dbFactory, NotificationService notif)
        {
            _dbFactory = dbFactory;
            _notif = notif;
        }

        // ── שליפת כל הרופאים ─────────────────────────────────────
        public async Task<List<Doctor>> GetDoctorsAsync(string? department = null)
        {
            using var db = _dbFactory.CreateDbContext();
            var query = db.Doctors.Where(d => d.IsActive);
            if (!string.IsNullOrEmpty(department))
                query = query.Where(d => d.Department == department);
            return await query.ToListAsync();
        }

        public async Task<List<string>> GetDepartmentsAsync()
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Doctors
                .Where(d => d.IsActive)
                .Select(d => d.Department)
                .Distinct()
                .ToListAsync();
        }

        // ── שעות פנויות לרופא בתאריך ─────────────────────────────
        public async Task<List<string>> GetAvailableSlotsAsync(int doctorId, DateTime date)
        {
            using var db = _dbFactory.CreateDbContext();

            // שעות תפוסות לאותו רופא באותו תאריך
            var takenSlots = await db.Appointments
                .Where(a => a.DoctorId == doctorId
                         && a.Date.Date == date.Date
                         && a.Status != AppointmentStatus.Cancelled)
                .Select(a => a.Time)
                .ToListAsync();

            // להחזיר רק פנויות
            return AllTimeSlots.Where(s => !takenSlots.Contains(s)).ToList();
        }

        // ── קביעת תור ────────────────────────────────────────────
        public async Task<(bool Success, string Message)> BookAsync(
            int userId, int doctorId, DateTime date, string time, string reason, string patientIdNumber)
        {
            // ולידציה תאריך בצד השרת
            if (date.Date < DateTime.Today)
                return (false, "לא ניתן לקבוע תור לתאריך שעבר");
            if (date.Date > DateTime.Today.AddYears(5))
                return (false, "לא ניתן לקבוע תור ליותר מ-5 שנים קדימה");
            if (date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday)
                return (false, "המרפאה סגורה בשישי ושבת");

            using var db = _dbFactory.CreateDbContext();

            // בדיקה שהשעה לא תפוסה (הגנה כפולה)
            bool isSlotTaken = await db.Appointments.AnyAsync(a =>
                a.DoctorId == doctorId &&
                a.Date.Date == date.Date &&
                a.Time == time &&
                a.Status != AppointmentStatus.Cancelled);

            if (isSlotTaken)
                return (false, "השעה כבר תפוסה, בחר שעה אחרת");

            // בדיקה שהמשתמש לא כבר קבע תור אצל אותו רופא באותו יום
            bool alreadyBooked = await db.Appointments.AnyAsync(a =>
                a.UserId == userId &&
                a.DoctorId == doctorId &&
                a.Date.Date == date.Date &&
                a.Status != AppointmentStatus.Cancelled);

            if (alreadyBooked)
                return (false, "כבר קבעת תור אצל רופא זה באותו יום");

            var appointment = new Appointment
            {
                UserId = userId,
                DoctorId = doctorId,
                Date = date,
                Time = time,
                Reason = reason,
                PatientIdNumber = patientIdNumber,
                Status = AppointmentStatus.Confirmed
            };

            db.Appointments.Add(appointment);
            await db.SaveChangesAsync();

            // שלח התראה למשתמש
            var doc = await db.Doctors.FindAsync(doctorId);
            _notif.Notify(userId, $"✓ תור נקבע אצל {doc?.Name} ל-{date:dd/MM/yyyy} שעה {time}", "success");

            return (true, "התור נקבע בהצלחה!");
        }

        // ── ביטול תור ────────────────────────────────────────────
        public async Task<(bool Success, string Message)> CancelAsync(int appointmentId, int requestingUserId, bool isAdmin = false)
        {
            using var db = _dbFactory.CreateDbContext();
            var appt = await db.Appointments.FindAsync(appointmentId);

            if (appt == null)
                return (false, "התור לא נמצא");

            // רק הבעלים או אדמין יכולים לבטל
            if (!isAdmin && appt.UserId != requestingUserId)
                return (false, "אין לך הרשאה לבטל תור זה");

            if (appt.Status == AppointmentStatus.Cancelled)
                return (false, "התור כבר בוטל");

            appt.Status = AppointmentStatus.Cancelled;
            await db.SaveChangesAsync();

            // שלח התראה לבעל התור
            _notif.Notify(appt.UserId, "✗ תורך בוטל בהצלחה", "warning");

            return (true, "התור בוטל בהצלחה");
        }

        // ── אישור תור (אדמין) ────────────────────────────────────
        public async Task ConfirmAsync(int appointmentId)
        {
            using var db = _dbFactory.CreateDbContext();
            var appt = await db.Appointments.FindAsync(appointmentId);
            if (appt != null)
            {
                appt.Status = AppointmentStatus.Confirmed;
                await db.SaveChangesAsync();
            }
        }

        // ── תורים של משתמש ───────────────────────────────────────
        public async Task<List<Appointment>> GetUserAppointmentsAsync(int userId)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();
        }

        // ── כל התורים (אדמין) ────────────────────────────────────
        public async Task<List<Appointment>> GetAllAppointmentsAsync()
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Appointments
                .Include(a => a.User)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.Date)
                .ToListAsync();
        }

        // ── סטטיסטיקות (אדמין) ───────────────────────────────────
        public async Task<(int Total, int Today, int Pending, int Cancelled)> GetStatsAsync()
        {
            using var db = _dbFactory.CreateDbContext();
            var all = await db.Appointments.ToListAsync();
            return (
                Total:     all.Count,
                Today:     all.Count(a => a.Date.Date == DateTime.Today && a.Status != AppointmentStatus.Cancelled),
                Pending:   all.Count(a => a.Status == AppointmentStatus.Pending),
                Cancelled: all.Count(a => a.Status == AppointmentStatus.Cancelled)
            );
        }

        // ── ניהול רופאים (אדמין) ─────────────────────────────────
        public async Task AddDoctorAsync(Doctor doctor)
        {
            using var db = _dbFactory.CreateDbContext();
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();
        }

        public async Task DeleteDoctorAsync(int doctorId)
        {
            using var db = _dbFactory.CreateDbContext();
            var doctor = await db.Doctors.FindAsync(doctorId);
            if (doctor != null)
            {
                doctor.IsActive = false; // Soft delete
                await db.SaveChangesAsync();
            }
        }

        // ── ניהול משתמשים (אדמין) ────────────────────────────────
        public async Task<List<User>> GetAllUsersAsync()
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Users
                .Include(u => u.Appointments)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        // ── תורים של רופא ────────────────────────────────────────────
        public async Task<List<Appointment>> GetDoctorAppointmentsAsync(int doctorId)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Appointments
                .Include(a => a.User)
                .Include(a => a.Doctor)
                .Where(a => a.DoctorId == doctorId)
                .OrderByDescending(a => a.Date)
                .ThenBy(a => a.Time)
                .ToListAsync();
        }

        public async Task<int?> GetDoctorIdByUserIdAsync(int userId)
        {
            using var db = _dbFactory.CreateDbContext();
            var user = await db.Users.FindAsync(userId);
            return user?.DoctorId;
        }
        }
    }

