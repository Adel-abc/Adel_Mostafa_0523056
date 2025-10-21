using System.ComponentModel.DataAnnotations;

namespace Adel_Mostafa_0523056.DTOsFolder.CompetitionDTOsFolder
{
    public class ViewTeamCom
    {
        public string Locatoin { get; set; }
        public List<comp> competittions { get; set; } = new List<comp>();
    }
    public class comp
    {
        public int ID { get; set; }
        [Required]
        public string Title { get; set; }
        public string Location { get; set; }
        public int totalTeams { get; set; }
    }
}
