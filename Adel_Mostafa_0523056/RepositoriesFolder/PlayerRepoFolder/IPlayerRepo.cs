using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;

namespace Adel_Mostafa_0523056.RepositoriesFolder.PlayerRepo
{
    public interface IPlayerRepo : IGenericRepo<Player>
    {
        Task<List<Player>> GetPlayers();
    }
}
