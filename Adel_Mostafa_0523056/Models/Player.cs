using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Adel_Mostafa_0523056.Models
{
    public class Player
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string FullName { get; set; }
        public string Position { get; set; }
        public int Age { get; set; }
        public int TeamID { get; set; }
        [ForeignKey(nameof(TeamID))]
        public Team? teamPlayer { get; set; }
    }
}
