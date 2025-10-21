using Adel_Mostafa_0523056.ApplicationDbContextFolder;
using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;
using Microsoft.EntityFrameworkCore;

namespace Adel_Mostafa_0523056.RepositoriesFolder.CompetitionRepoFolder
{
    public class CompetitionRepo : GenericRepo<Competition>, ICompetitionRepo
    {
        public CompetitionRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Competition>> GetCompetitionss()
        {
            return await _context.competitions.Include(x => x.teamsList).ToListAsync();
        }
    }
}
