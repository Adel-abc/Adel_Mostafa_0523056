using Adel_Mostafa_0523056.DTOsFolder.TeamDTOsFolder;
using Adel_Mostafa_0523056.Models;
using Adel_Mostafa_0523056.RepositoriesFolder.CoachRepoFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.TeamRepoFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Adel_Mostafa_0523056.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ITeamRepo _teamrepo;
        private readonly ICoachRepo _coachrepo;
        public TeamController(ITeamRepo teamrepo, ICoachRepo coacherepo)
        {
            _teamrepo = teamrepo;
            _coachrepo = coacherepo;
        }

        [HttpPost]
        public async Task<IActionResult> AddTeam(CreateTeam dto)
        {
            var check = await _coachrepo.GetById(dto.CoachID);
            if(check == null)
                return BadRequest("Coach Not Found");
            

            var req = new Team
            {
                Name = dto.Name,
                City = dto.City,
                CoachID = dto.CoachID,
            };

            await _teamrepo.Add(req);
            await _teamrepo.SavaChanges();
            return Created();
        }

        [HttpGet("noncompetition")]
        public async Task<IActionResult> Getnoncom()
        {
            var teams = await _teamrepo.GetTeamsNonCom();

            var response = teams.Select(x => new TeamsNonDTO
            { 
                ID = x.ID,
                Name = x.Name,
                City = x.City,
                CoachID = x.CoachID,
                NumberOfPlayers = x.players.Count()
            }).ToList();
            

            return Ok(response);
        }
    }
}
