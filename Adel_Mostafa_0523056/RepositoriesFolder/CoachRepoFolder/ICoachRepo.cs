using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;

namespace Adel_Mostafa_0523056.RepositoriesFolder.CoachRepoFolder
{
    public interface ICoachRepo : IGenericRepo<Coach>
    {
        Task<List<Coach>> GetCoachesWithTeams();
        Task<Coach> GetCoachWithTeam(int id);
    }
}
