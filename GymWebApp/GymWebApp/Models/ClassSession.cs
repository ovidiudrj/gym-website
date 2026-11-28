using System.ComponentModel.DataAnnotations;

namespace GymWebApp.Models
{
    public class ClassSession
    {
        public int Id { get; set; }
        public int FitnessClassId { get; set; }
        public FitnessClass? FitnessClass { get; set; }
        [Display(Name = "Day of Week")]
        public DayOfWeek DayOfWeek { get; set; }
        [Display (Name ="Start Time")]
        public TimeOnly StartTime {  get; set; }
    }
}
