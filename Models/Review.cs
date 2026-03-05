namespace MediBook.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int DoctorId { get; set; }
        public int AppointmentId { get; set; }
        public int Stars { get; set; } // 1-5
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public User? User { get; set; }
        public Doctor? Doctor { get; set; }
        public Appointment? Appointment { get; set; }
    }
}
