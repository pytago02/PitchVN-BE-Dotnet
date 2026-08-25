using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.Services.TournamentTeamService;
using pitch_vn_be_dotnet.DTOs.TournamentTeam;

namespace pitch_vn_be_dotnet.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TournamentTeamsController : ControllerBase
    {
        private readonly ITournamentTeamService _service;

        public TournamentTeamsController(ITournamentTeamService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTournamentTeamDto dto)
        {
            var entity = await _service.CreateAsync(dto);
            return Ok(entity);
        }
    }
}
