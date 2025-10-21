using System.ComponentModel.DataAnnotations;

namespace Adel_Mostafa_0523056.Models
{
    public class Competition
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Title { get; set; }
        public string Location { get; set; }
        public DateTime _Date { get; set; }
        public List<Team>? teamsList { get; set; }
    }
}
