using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Adel_Mostafa_0523056.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Team
    {
        [Key] 
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        public string City { get; set; }
        public int CoachID { get; set; }
        [ForeignKey(nameof(CoachID))]
        public Coach? coach { get; set; }
        public List<Player>? players { get; set; }
        public List<Competition>? competitions { get; set; }
    }
}
