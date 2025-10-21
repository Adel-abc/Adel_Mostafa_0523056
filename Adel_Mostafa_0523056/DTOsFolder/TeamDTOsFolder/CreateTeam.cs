using System.ComponentModel.DataAnnotations;

namespace Adel_Mostafa_0523056.DTOsFolder.TeamDTOsFolder
{
    public class CreateTeam
    {
        [Required]
        public string Name { get; set; }
        public string City { get; set; }
        [Required]
        public int CoachID { get; set; }
    }
}
