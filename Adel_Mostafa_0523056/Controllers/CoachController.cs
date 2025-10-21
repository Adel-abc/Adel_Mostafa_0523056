using Adel_Mostafa_0523056.DTOsFolder.CoachDTOsFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.CoachRepoFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Adel_Mostafa_0523056.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachController : ControllerBase
    {
        private readonly ICoachRepo _coachrepo;
        public CoachController(ICoachRepo coachrepo)
        {
            _coachrepo = coachrepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetOne()
        {
            var coaches = await _coachrepo.GetCoachesWithTeams();

            var response = coaches.Select(x => new GetAll
            {
                ID = x.ID,
                Name = x.Name,
                ExperienceYears = x.ExperienceYears,
                Specialization = x.Specialization,
                
                tteam = new Tteam
                {
                    ID = x.teamCoach?.ID?? 1,
                    Name = x.teamCoach?.Name?? "Null",
                    City = x.teamCoach?.City ?? "Null"
                }
            }).GroupBy(x => x.Specialization).ToList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSecond(int id)
        {
            var coaches = await _coachrepo.GetCoachWithTeam(id);
            if (coaches == null)
                return NotFound("Try Other Id");

            var response = new GetSpecific
            {
                Name = coaches.Name,
                Specialization = coaches.Specialization,
                ExperienceYears = coaches.ExperienceYears,
                tteam = new TteamSpecific
                {
                    Name = coaches.teamCoach?.Name ?? "Defalut Value",
                    City = coaches?.teamCoach?.City ?? "Defalut Value",
                    NumberOfTotalPlayers = coaches.teamCoach.players.Count()
                }
            };
            return Ok(response);
        }
    }
}
