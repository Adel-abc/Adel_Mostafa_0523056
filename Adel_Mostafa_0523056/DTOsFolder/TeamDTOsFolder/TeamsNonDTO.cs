using System.ComponentModel.DataAnnotations;

namespace Adel_Mostafa_0523056.DTOsFolder.TeamDTOsFolder
{
    public class TeamsNonDTO
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        public string City { get; set; }
        public int CoachID { get; set; }
        public int NumberOfPlayers { get; set; }
    }
}
