using System.ComponentModel.DataAnnotations;
using Adel_Mostafa_0523056.Models;

namespace Adel_Mostafa_0523056.DTOsFolder.CoachDTOsFolder
{
    public class GetAll
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Specialization { get; set; }
        [Required]
        public int ExperienceYears { get; set; }
        public Tteam? tteam { get; set; } = null;
    }
    public class Tteam
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        public string City { get; set; }
        //comment
    }
}
