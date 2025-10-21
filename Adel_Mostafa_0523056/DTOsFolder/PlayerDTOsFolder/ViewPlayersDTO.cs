namespace Adel_Mostafa_0523056.DTOsFolder.PlayerDTOsFolder
{
    public class ViewPlayersDTO
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public int Age { get; set; }
        public string TeamName { get; set; }
        public YPlayer YoungPlayer { get; set; }
    }
    public class YPlayer
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public int Age { get; set; }
    }
}
