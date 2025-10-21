using Adel_Mostafa_0523056.DTOsFolder.PlayerDTOsFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.PlayerRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Adel_Mostafa_0523056.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerRepo _playerRepo;
        public PlayerController(IPlayerRepo playerRepo)
        {
            _playerRepo = playerRepo;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult > Update(int id, UpdatePlayerDTO dto)
        {
            
            var quere = await _playerRepo.GetById(id);
            if (quere == null)
                return BadRequest("Try other ID");
            
            quere.Position = dto.Position;
            _playerRepo.Update(quere);
            await _playerRepo.SavaChanges();
            return Ok("Updated");
        }

        [HttpGet("topYoung")]
        public async Task<IActionResult> GetPlayers()
        {
            var palyers = await _playerRepo.GetPlayers();
            var young = palyers.Min(x => x.Age);
            var res = palyers.Select(x => new ViewPlayersDTO
            {
                FullName = x.FullName,
                Position = x.Position,
                Age = x.Age,
                TeamName = x.teamPlayer.Name
            }).GroupBy(x => x.TeamName).ToList();
            
            return Ok(new { res, young});
        }
    }
}
