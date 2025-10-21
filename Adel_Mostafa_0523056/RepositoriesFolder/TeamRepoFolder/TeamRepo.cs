using Adel_Mostafa_0523056.ApplicationDbContextFolder;
using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Adel_Mostafa_0523056.RepositoriesFolder.TeamRepoFolder
{
    public class TeamRepo : GenericRepo<Team>, ITeamRepo
    {
        public TeamRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Team>> GetTeamsNonCom()
        {
            return await _context.teams.Include(x => x.players).Include(x => x.competitions).Where(x => x.competitions.Count() == 0).ToListAsync();
        }
    }
}
