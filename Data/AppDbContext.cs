using Microsoft.EntityFrameworkCore;
using MediBook.Models;

namespace MediBook.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relationships
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.User)
                .WithMany(u => u.Appointments)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Review relationships
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User).WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Doctor).WithMany(d => d.Reviews)
                .HasForeignKey(r => r.DoctorId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Appointment).WithOne(a => a.Review)
                .HasForeignKey<Review>(r => r.AppointmentId).OnDelete(DeleteBehavior.Cascade);
            // Each appointment can only have one review
            modelBuilder.Entity<Review>()
                .HasIndex(r => r.AppointmentId).IsUnique();

            // SEED DATA - נתוני ברירת מחדל
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "מנהל מערכת",
                    Email = "admin@medibook.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    Phone = "050-0000000",
                    HMO = "כללית",
                    Role = "Admin",
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new User
                {
                    Id = 2,
                    FullName = "ישראל ישראלי",
                    Email = "user@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
                    Phone = "050-1234567",
                    HMO = "מכבי",
                    Role = "User",
                    CreatedAt = new DateTime(2026, 1, 15)
                }
            );

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "ד\"ר אברהם כהן",   Specialty = "קרדיולוגיה",   Department = "לב",     ImageEmoji = "👨", Rating = 4.9 },
                new Doctor { Id = 2, Name = "ד\"ר שרה לוי",     Specialty = "רפואת ילדים",  Department = "ילדים",  ImageEmoji = "👩", Rating = 5.0 },
                new Doctor { Id = 3, Name = "ד\"ר דניאל מזרחי", Specialty = "אורתופדיה",    Department = "עצמות",  ImageEmoji = "👨", Rating = 4.8 },
                new Doctor { Id = 4, Name = "ד\"ר מיכל רפאלי",  Specialty = "עיניים",       Department = "עיניים", ImageEmoji = "👩", Rating = 4.7 },
                new Doctor { Id = 5, Name = "ד\"ר יוסי פרץ",    Specialty = "רפואת משפחה",  Department = "משפחה",  ImageEmoji = "👨", Rating = 4.9 },
                new Doctor { Id = 6, Name = "ד\"ר נועה ברק",    Specialty = "עור",           Department = "עור",    ImageEmoji = "👩", Rating = 4.8 }
            );
        }
    }
}
