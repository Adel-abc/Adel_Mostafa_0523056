using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;

namespace Adel_Mostafa_0523056.RepositoriesFolder.CompetitionRepoFolder
{
    public interface ICompetitionRepo : IGenericRepo<Competition>
    {
        Task<List<Competition>> GetCompetitionss();
    }
}
