namespace MediBook.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string ImageEmoji { get; set; } = "👨‍⚕️";
        public double Rating { get; set; } = 5.0;
        public bool IsActive { get; set; } = true;

        // Navigation
        public List<Appointment> Appointments { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}

