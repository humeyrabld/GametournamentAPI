using GameTournamentApi.Dtos;
using GameTournamentApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameTournamentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TournamentsController : ControllerBase
    {
        private readonly ITournamentService _tournamentService;

        public TournamentsController(ITournamentService tournamentService)
        {
            _tournamentService = tournamentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTournament([FromBody] TournamentCreateDTO tournamentCreateDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var tournament = await _tournamentService.CreateTournamentAsync(tournamentCreateDTO);
            return CreatedAtAction(nameof(GetTournamentById), new { id = tournament.Id }, tournament);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTournaments()
        {
            var tournaments = await _tournamentService.GetAllTournamentsAsync();
            return Ok(tournaments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTournamentById(int id)
        {
            var tournament = await _tournamentService.GetTournamentByIdAsync(id);
            if (tournament == null) return NotFound();

            return Ok(tournament);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTournament(int id, [FromBody] TournamentUpdateDTO tournamentUpdateDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _tournamentService.UpdateTournamentAsync(id, tournamentUpdateDTO);
            if (!result) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTournament(int id)
        {
            var result = await _tournamentService.DeleteTournamentAsync(id);
            if (!result) return NotFound();

            return NoContent();
        }
    }
}
