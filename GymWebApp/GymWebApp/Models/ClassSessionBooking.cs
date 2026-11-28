namespace GymWebApp.Models
{
    public class ClassSessionBooking
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";
        public AppUser? User { get; set; }

        public int ClassSessionId { get; set; }
        public ClassSession? ClassSession { get; set; }

        public DateOnly Date {  get; set; }
    }
}
