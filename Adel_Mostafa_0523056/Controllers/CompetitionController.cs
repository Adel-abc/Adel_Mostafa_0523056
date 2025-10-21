using Adel_Mostafa_0523056.DTOsFolder.CompetitionDTOsFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.CompetitionRepoFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.TeamRepoFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Adel_Mostafa_0523056.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompetitionController : ControllerBase
    {
        private readonly ICompetitionRepo _competitionRepo;
        private readonly ITeamRepo _teamrepo;

        public CompetitionController(ICompetitionRepo comrepo, ITeamRepo trepo)
        {
            _competitionRepo = comrepo;
            _teamrepo = trepo;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var quere = await _competitionRepo.GetById(id);
            if (quere == null)
                return BadRequest();
            _competitionRepo.Delete(quere);
            await _competitionRepo.SavaChanges();
            return NoContent();
        }

        [HttpGet("teamCount")]
        public async Task<IActionResult> Getcom()
        {
            var competittions = await _competitionRepo.GetCompetitionss();
            var teams = await _teamrepo.GetAll();

            var res = competittions.Select(x => new ViewTeamCom
            {
                Locatoin = x.Location,
                competittions = new List<comp>(),

                
            }).ToList();
            return Ok(res); 
        }
    }
}
