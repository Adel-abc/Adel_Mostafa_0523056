using System.ComponentModel.DataAnnotations;

namespace Adel_Mostafa_0523056.DTOsFolder.CoachDTOsFolder
{
    public class GetSpecific
    {
        public string Name { get; set; }
        public string? Specialization { get; set; }
        [Required]
        public int ExperienceYears { get; set; }
        public TteamSpecific tteam { get; set; }
    }
    public class TteamSpecific
    {
        public string Name { get; set; }
        public string City { get; set; }
        public int NumberOfTotalPlayers { get; set; }
        //coment
    }
}
