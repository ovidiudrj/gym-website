namespace GymWebApp.Models
{
    public class ClassSession
    {
        public int Id { get; set; }
        public int FitnessClassId { get; set; }
        public FitnessClass? FitnessClass { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime {  get; set; }
    }
}
