using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StateController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StateController> _logger;

        public StateController(ApplicationDbContext context, ILogger<StateController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/State
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StateDto>>> GetAllStates()
        {
            var stateList = await _context.States
                .AsNoTracking()
                .Select(s => new StateDto
                {
                    StateId = s.StateId,
                    CountryId = s.CountryId,
                    StateCode = s.StateCode ?? string.Empty,
                    StateName = s.StateName ?? string.Empty,
                    GSTStateCode = s.GSTStateCode,
                    IsActive = s.IsActive ?? false,
                    CreatedBy = s.CreatedBy,
                    CreatedDate = s.CreatedDate,
                    ModifiedBy = s.ModifiedBy,
                    ModifiedAt = s.ModifiedAt
                })
                .ToListAsync();

            return Ok(stateList);
        }

        // GET: api/State/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StateDto>> GetStateById(int id)
        {
            var state = await _context.States
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StateId == id);

            if (state == null)
            {
                return NotFound(new { Message = $"State with Id {id} not found." });
            }

            var stateDto = new StateDto
            {
                StateId = state.StateId,
                CountryId = state.CountryId,
                StateCode = state.StateCode ?? string.Empty,
                StateName = state.StateName ?? string.Empty,
                GSTStateCode = state.GSTStateCode,
                IsActive = state.IsActive ?? false,
                CreatedBy = state.CreatedBy,
                CreatedDate = state.CreatedDate,
                ModifiedBy = state.ModifiedBy,
                ModifiedAt = state.ModifiedAt
            };

            return Ok(stateDto);
        }

        // POST: api/State
        [HttpPost]
        public async Task<ActionResult<StateDto>> CreateState([FromBody] StateDto stateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateStateCode = await _context.States
                .AsNoTracking()
                .AnyAsync(s => s.StateCode == stateDto.StateCode);

            if (isDuplicateStateCode)
            {
                return Conflict(new { Message = $"StateCode '{stateDto.StateCode}' already exists." });
            }

            var newState = new State
            {
                CountryId = stateDto.CountryId,
                StateCode = stateDto.StateCode.Trim(),
                StateName = stateDto.StateName.Trim(),
                GSTStateCode = stateDto.GSTStateCode?.Trim(),
                IsActive = stateDto.IsActive,
                CreatedBy = stateDto.CreatedBy,
                CreatedDate = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.States.Add(newState);
            await _context.SaveChangesAsync();

            stateDto.StateId = newState.StateId;
            stateDto.CreatedDate = newState.CreatedDate;

            return CreatedAtAction(nameof(GetStateById), new { id = newState.StateId }, stateDto);
        }

        // PUT: api/State/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateState(int id, [FromBody] StateDto stateDto)
        {
            if (id != stateDto.StateId)
            {
                return BadRequest(new { Message = "StateId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingState = await _context.States.FirstOrDefaultAsync(s => s.StateId == id);

            if (existingState == null)
            {
                return NotFound(new { Message = $"State with Id {id} not found." });
            }

            var isDuplicateStateCode = await _context.States
                .AsNoTracking()
                .AnyAsync(s => s.StateCode == stateDto.StateCode && s.StateId != id);

            if (isDuplicateStateCode)
            {
                return Conflict(new { Message = $"StateCode '{stateDto.StateCode}' already exists." });
            }

            existingState.CountryId = stateDto.CountryId;
            existingState.StateCode = stateDto.StateCode.Trim();
            existingState.StateName = stateDto.StateName.Trim();
            existingState.GSTStateCode = stateDto.GSTStateCode?.Trim();
            existingState.IsActive = stateDto.IsActive;
            existingState.ModifiedBy = stateDto.ModifiedBy;
            existingState.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedDate intentionally not overwritten on update

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var stillExists = await _context.States.AnyAsync(s => s.StateId == id);
                if (!stillExists)
                {
                    return NotFound(new { Message = $"State with Id {id} not found." });
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/State/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteState(int id)
        {
            var state = await _context.States.FirstOrDefaultAsync(s => s.StateId == id);

            if (state == null)
            {
                return NotFound(new { Message = $"State with Id {id} not found." });
            }

            _context.States.Remove(state);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}