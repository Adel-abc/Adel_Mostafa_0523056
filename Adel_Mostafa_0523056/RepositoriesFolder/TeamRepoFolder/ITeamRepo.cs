using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;

namespace Adel_Mostafa_0523056.RepositoriesFolder.TeamRepoFolder
{
    public interface ITeamRepo : IGenericRepo<Team>
    {
        Task<List<Team>> GetTeamsNonCom();
    }
}
