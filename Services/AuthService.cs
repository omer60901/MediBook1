using MediBook.Data;
using MediBook.Models;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Services
{
    /// <summary>
    /// מנהל את ההתחברות, הרשמה והסשן של המשתמש.
    /// זהו Singleton כדי ששינויים יישמרו בין דפים.
    /// </summary>
    public class AuthService
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        // המשתמש המחובר כרגע
        public User? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;
        public bool IsAdmin => CurrentUser?.Role == "Admin";
        public bool IsDoctor => CurrentUser?.Role == "Doctor";

        // אירוע שמודיע לכל הרכיבים שמצב ההתחברות השתנה
        public event Action? OnAuthStateChanged;

        public AuthService(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // ── התחברות ──────────────────────────────────────────────
        public async Task<(bool Success, string Message)> LoginAsync(string email, string password)
        {
            using var db = _dbFactory.CreateDbContext();
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return (false, "אימייל לא קיים במערכת");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (false, "סיסמה שגויה");

            CurrentUser = user;
            OnAuthStateChanged?.Invoke();
            return (true, $"ברוך הבא, {user.FullName}!");
        }

        // ── הרשמה ────────────────────────────────────────────────
        public async Task<(bool Success, string Message)> RegisterAsync(
            string fullName, string email, string password, string phone, string hmo)
        {
            using var db = _dbFactory.CreateDbContext();

            // בדיקה שהאימייל לא תפוס
            if (await db.Users.AnyAsync(u => u.Email == email))
                return (false, "האימייל כבר קיים במערכת");

            if (password.Length < 6)
                return (false, "הסיסמה חייבת להכיל לפחות 6 תווים");

            var newUser = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Phone = phone,
                HMO = hmo,
                Role = "User"
            };

            db.Users.Add(newUser);
            await db.SaveChangesAsync();

            CurrentUser = newUser;
            OnAuthStateChanged?.Invoke();
            return (true, "החשבון נוצר בהצלחה!");
        }

        // ── הרשמת רופא (אדמין יוצר) ─────────────────────────────────
        public async Task<(bool Success, string Message)> RegisterDoctorAsync(
            string fullName, string email, string password, int doctorId)
        {
            using var db = _dbFactory.CreateDbContext();
            if (await db.Users.AnyAsync(u => u.Email == email))
                return (false, "האימייל כבר קיים");

            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Phone = "",
                HMO = "",
                Role = "Doctor",
                DoctorId = doctorId
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return (true, "החשבון נוצר");
        }

        // ── התנתקות ──────────────────────────────────────────────
        public void Logout()
        {
            CurrentUser = null;
            OnAuthStateChanged?.Invoke();
        }
    }
}
