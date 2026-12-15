using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymWebApp.Models
{
    public class MembershipPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        [Precision(18, 2)]
        public decimal Price { get; set; }
    
        [Display(Name = "Duration")]
        [Range(1, 365)]
        public int DurationDays { get; set; }
    }
}
