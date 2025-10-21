using System.ComponentModel.DataAnnotations;

namespace Adel_Mostafa_0523056.Models
{
    public class Coach
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string  Name { get; set; }
        public string? Specialization { get; set; }
        [Required]
        public int ExperienceYears { get; set; }
        public Team? teamCoach { get; set; }
    }
}
