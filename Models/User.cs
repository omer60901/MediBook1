namespace MediBook.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string HMO { get; set; } = string.Empty; // קופת חולים
        public string Role { get; set; } = "User"; // "User", "Admin", "Doctor"
        public int? DoctorId { get; set; } = null;  // קישור לרופא
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public List<Appointment> Appointments { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}

