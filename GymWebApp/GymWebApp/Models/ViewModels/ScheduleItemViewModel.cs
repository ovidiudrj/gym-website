namespace GymWebApp.Models.ViewModels
{
    public class ScheduleItemViewModel
    {
        public ClassSession Session { get; set; } = null!;
        public DateOnly Date {  get; set; }
        public int SpotsLeft { get; set; }
    }
}
