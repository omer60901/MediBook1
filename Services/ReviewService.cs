using MediBook.Data;
using MediBook.Models;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Services
{
    public class ReviewService
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public ReviewService(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // האם המשתמש כבר דירג תור זה?
        public async Task<bool> HasReviewedAsync(int appointmentId)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Reviews.AnyAsync(r => r.AppointmentId == appointmentId);
        }

        // הוסף דירוג
        public async Task<(bool Success, string Message)> AddReviewAsync(
            int userId, int doctorId, int appointmentId, int stars, string comment)
        {
            using var db = _dbFactory.CreateDbContext();

            if (await db.Reviews.AnyAsync(r => r.AppointmentId == appointmentId))
                return (false, "כבר דירגת ביקור זה");

            if (stars < 1 || stars > 5)
                return (false, "דירוג לא תקין");

            db.Reviews.Add(new Review
            {
                UserId = userId,
                DoctorId = doctorId,
                AppointmentId = appointmentId,
                Stars = stars,
                Comment = comment
            });

            await db.SaveChangesAsync();

            // עדכן את הדירוג הממוצע של הרופא
            await UpdateDoctorRatingAsync(doctorId);

            return (true, "תודה על הדירוג!");
        }

        // עדכון דירוג ממוצע
        private async Task UpdateDoctorRatingAsync(int doctorId)
        {
            using var db = _dbFactory.CreateDbContext();
            var avg = await db.Reviews
                .Where(r => r.DoctorId == doctorId)
                .AverageAsync(r => (double)r.Stars);

            var doctor = await db.Doctors.FindAsync(doctorId);
            if (doctor != null)
            {
                doctor.Rating = Math.Round(avg, 1);
                await db.SaveChangesAsync();
            }
        }

        // כל הדירוגים של רופא
        public async Task<List<Review>> GetDoctorReviewsAsync(int doctorId)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Reviews
                .Include(r => r.User)
                .Where(r => r.DoctorId == doctorId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
