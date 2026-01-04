using CS_PROJ_TEST_NEW.Models.DTOs.Teams;
using CS_PROJ_TEST_NEW.Services.Teams;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CS_PROJ_TEST_NEW.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly ITeamService _service;

        public TeamsController(ITeamService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<TeamResponseDto>>> GetAll(CancellationToken ct)
        {
            var data = await _service.GetAllAsync(ct);
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<TeamResponseDto>> Create([FromBody] TeamCreateDto dto, CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(GetById), new { ID = created.ID }, created);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TeamResponseDto>> GetById(int id, CancellationToken ct)
        {
            var team = await _service.GetByIdAsync(id, ct);
            if (team is null) return NotFound();

            return Ok(team);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TeamUpdateDto dto, CancellationToken ct)
        {
            var ok = await _service.UpdateAsync(id, dto, ct);
            if (!ok) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var ok = await _service.DeleteAsync(id, ct);
            if (!ok) return NotFound();

            return NoContent();
        }

    }
}
