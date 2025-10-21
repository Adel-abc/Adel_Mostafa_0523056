using Adel_Mostafa_0523056.ApplicationDbContextFolder;
using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;
using Microsoft.EntityFrameworkCore;

namespace Adel_Mostafa_0523056.RepositoriesFolder.PlayerRepo
{
    public class PlayerRepo : GenericRepo<Player>, IPlayerRepo
    {
        public PlayerRepo(AppDbContext context) : base(context)
        {

        }

        public async Task<List<Player>> GetPlayers()
        {
            return await _context.players.Include(x => x.teamPlayer).OrderBy(x => x.Age).ToListAsync();
        }
    }
}
