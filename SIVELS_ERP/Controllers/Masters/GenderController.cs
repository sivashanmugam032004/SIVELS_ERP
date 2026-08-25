using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/gender")]
    public class GenderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GenderController> _logger;

        public GenderController(ApplicationDbContext context, ILogger<GenderController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/gender
        // Returns ALL records (active + inactive). Frontend decides how to display status.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GenderMasterDto>>> GetAllGenders()
        {
            var genderList = await _context.GenderMasters
                .AsNoTracking()
                .Select(g => new GenderMasterDto
                {
                    GenderId = g.GenderId,
                    GenderCode = g.GenderCode ?? string.Empty,
                    GenderName = g.GenderName ?? string.Empty,
                    IsActive = g.IsActive,
                    CreatedBy = g.CreatedBy,
                    CreatedAt = g.CreatedAt,
                    ModifiedBy = g.ModifiedBy,
                    ModifiedAt = g.ModifiedAt
                })
                .ToListAsync();

            return Ok(genderList);
        }

        // GET: api/gender/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GenderMasterDto>> GetGenderById(int id)
        {
            var gender = await _context.GenderMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.GenderId == id);

            if (gender == null)
            {
                return NotFound(new { Message = $"Gender with Id {id} not found." });
            }

            var genderDto = new GenderMasterDto
            {
                GenderId = gender.GenderId,
                GenderCode = gender.GenderCode ?? string.Empty,
                GenderName = gender.GenderName ?? string.Empty,
                IsActive = gender.IsActive,
                CreatedBy = gender.CreatedBy,
                CreatedAt = gender.CreatedAt,
                ModifiedBy = gender.ModifiedBy,
                ModifiedAt = gender.ModifiedAt
            };

            return Ok(genderDto);
        }

        // POST: api/gender
        [HttpPost]
        public async Task<ActionResult<GenderMasterDto>> CreateGender([FromBody] GenderMasterDto genderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateCode = await _context.GenderMasters
                .AsNoTracking()
                .AnyAsync(g => g.GenderCode == genderDto.GenderCode);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"GenderCode '{genderDto.GenderCode}' already exists." });
            }

            var newGender = new GenderMaster
            {
                GenderCode = genderDto.GenderCode.Trim(),
                GenderName = genderDto.GenderName.Trim(),
                IsActive = genderDto.IsActive,
                CreatedBy = genderDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.GenderMasters.Add(newGender);
            await _context.SaveChangesAsync();

            genderDto.GenderId = newGender.GenderId;
            genderDto.CreatedAt = newGender.CreatedAt;

            return CreatedAtAction(nameof(GetGenderById), new { id = newGender.GenderId }, genderDto);
        }

        // PUT: api/gender/5
        // This is the only place IsActive changes — frontend sends isActive true/false when editing.
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateGender(int id, [FromBody] GenderMasterDto genderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingGender = await _context.GenderMasters.FirstOrDefaultAsync(g => g.GenderId == id);

            if (existingGender == null)
            {
                return NotFound(new { Message = $"Gender with Id {id} not found." });
            }

            var isDuplicateCode = await _context.GenderMasters
                .AsNoTracking()
                .AnyAsync(g => g.GenderCode == genderDto.GenderCode && g.GenderId != id);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"GenderCode '{genderDto.GenderCode}' already exists." });
            }

            existingGender.GenderCode = genderDto.GenderCode.Trim();
            existingGender.GenderName = genderDto.GenderName.Trim();
            existingGender.IsActive = genderDto.IsActive;
            existingGender.ModifiedBy = genderDto.ModifiedBy;
            existingGender.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/gender/5 (hard delete — permanently removes the row)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGender(int id)
        {
            var gender = await _context.GenderMasters.FirstOrDefaultAsync(g => g.GenderId == id);

            if (gender == null)
            {
                return NotFound(new { Message = $"Gender with Id {id} not found." });
            }

            _context.GenderMasters.Remove(gender);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}