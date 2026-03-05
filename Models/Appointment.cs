namespace MediBook.Models
{
    public enum AppointmentStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

    public class Appointment
    {
        public int Id { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public int DoctorId { get; set; }

        // Data
        public DateTime Date { get; set; }
        public string Time { get; set; } = string.Empty; // "09:00"
        public string Reason { get; set; } = string.Empty;
        public string PatientIdNumber { get; set; } = string.Empty; // תעודת זהות
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Confirmed;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public User? User { get; set; }
        public Doctor? Doctor { get; set; }
        public Review? Review { get; set; }
    }
}

