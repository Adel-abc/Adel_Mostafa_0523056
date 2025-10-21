using Adel_Mostafa_0523056.ApplicationDbContextFolder;
using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;
using Microsoft.EntityFrameworkCore;

namespace Adel_Mostafa_0523056.RepositoriesFolder.CoachRepoFolder
{
    public class CoachRepo : GenericRepo<Coach>, ICoachRepo
    {
        public CoachRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Coach>> GetCoachesWithTeams()
        {
            return await _context.coaches.Include(x => x.teamCoach).ToListAsync();
        }

        public async Task<Coach> GetCoachWithTeam(int id)
        {
            return await _context.coaches.Include(x => x.teamCoach).ThenInclude(x => x.players).FirstOrDefaultAsync(x => x.ID == id);
        }
    }
}
