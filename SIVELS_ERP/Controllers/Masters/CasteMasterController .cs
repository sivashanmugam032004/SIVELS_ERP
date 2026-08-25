// Controllers/Masters/CasteMasterController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SivelsERP.DTOs.Masters;
using SivelsERP.Models.Masters;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SivelsERP.Controllers.Masters
{
    [Route("api/masters/[controller]")]
    [ApiController]
    public class CasteMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CasteMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/masters/CasteMaster?includeInactive=false
        [HttpGet]
        public async Task<ActionResult> GetAllCastes([FromQuery] bool includeInactive = false)
        {
            var query = _context.CasteMasters.Include(c => c.Religion).AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(c => c.IsActive);
            }

            var castes = await query
                .OrderBy(c => c.CasteName)
                .Select(c => new CasteMasterResponseDto
                {
                    CasteId = c.CasteId,
                    ReligionId = c.ReligionId,
                    ReligionName = c.Religion.ReligionName,
                    CasteCategory = c.CasteCategory,
                    CasteName = c.CasteName,
                    ReservationCategory = c.ReservationCategory,
                    IsActive = c.IsActive,
                    CasteCode = c.CasteCode,
                    CreatedBy = c.CreatedBy,
                    CreatedAt = c.CreatedAt,
                    ModifiedBy = c.ModifiedBy,
                    ModifiedAt = c.ModifiedAt
                })
                .ToListAsync();

            return Ok(castes);
        }

        // GET: api/masters/CasteMaster/religion/3
        [HttpGet("religion/{religionId}")]
        public async Task<ActionResult> GetCastesByReligion(int religionId)
        {
            var religionExists = await _context.ReligionMasters.AnyAsync(r => r.ReligionId == religionId);

            if (!religionExists)
            {
                return NotFound(new { message = $"Religion with ID {religionId} not found" });
            }

            var castes = await _context.CasteMasters
                .Where(c => c.ReligionId == religionId && c.IsActive)
                .OrderBy(c => c.CasteName)
                .Select(c => new CasteMasterResponseDto
                {
                    CasteId = c.CasteId,
                    ReligionId = c.ReligionId,
                    ReligionName = c.Religion.ReligionName,
                    CasteCategory = c.CasteCategory,
                    CasteName = c.CasteName,
                    ReservationCategory = c.ReservationCategory,
                    IsActive = c.IsActive,
                    CasteCode = c.CasteCode,
                    CreatedBy = c.CreatedBy,
                    CreatedAt = c.CreatedAt,
                    ModifiedBy = c.ModifiedBy,
                    ModifiedAt = c.ModifiedAt
                })
                .ToListAsync();

            return Ok(castes);
        }

        // GET: api/masters/CasteMaster/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetCasteById(int id)
        {
            var caste = await _context.CasteMasters
                .Include(c => c.Religion)
                .FirstOrDefaultAsync(c => c.CasteId == id);

            if (caste == null)
            {
                return NotFound(new { message = $"Caste with ID {id} not found" });
            }

            var result = new CasteMasterResponseDto
            {
                CasteId = caste.CasteId,
                ReligionId = caste.ReligionId,
                ReligionName = caste.Religion.ReligionName,
                CasteCategory = caste.CasteCategory,
                CasteName = caste.CasteName,
                ReservationCategory = caste.ReservationCategory,
                IsActive = caste.IsActive,
                CasteCode = caste.CasteCode,
                CreatedBy = caste.CreatedBy,
                CreatedAt = caste.CreatedAt,
                ModifiedBy = caste.ModifiedBy,
                ModifiedAt = caste.ModifiedAt
            };

            return Ok(result);
        }

        // POST: api/masters/CasteMaster
        [HttpPost]
        public async Task<ActionResult> CreateCaste([FromBody] CreateCasteMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var religionExists = await _context.ReligionMasters
                .AnyAsync(r => r.ReligionId == dto.ReligionId && r.IsActive);

            if (!religionExists)
            {
                return BadRequest(new { message = "Selected religion does not exist or is inactive" });
            }

            var trimmedName = dto.CasteName.Trim();
            var trimmedCode = dto.CasteCode.Trim();

            var duplicateExists = await _context.CasteMasters.AnyAsync(c =>
                c.CasteCode.ToLower() == trimmedCode.ToLower() ||
                (c.ReligionId == dto.ReligionId && c.CasteName.ToLower() == trimmedName.ToLower()));

            if (duplicateExists)
            {
                return Conflict(new { message = "A caste with the same code, or the same name under this religion, already exists" });
            }

            var caste = new CasteMaster
            {
                ReligionId = dto.ReligionId,
                CasteCategory = dto.CasteCategory.Trim(),
                CasteName = trimmedName,
                ReservationCategory = dto.ReservationCategory.Trim(),
                CasteCode = trimmedCode,
                IsActive = true,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow
            };

            _context.CasteMasters.Add(caste);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCasteById), new { id = caste.CasteId }, caste);
        }

        // PUT: api/masters/CasteMaster/5
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCaste(int id, [FromBody] UpdateCasteMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var caste = await _context.CasteMasters.FindAsync(id);

            if (caste == null)
            {
                return NotFound(new { message = $"Caste with ID {id} not found" });
            }

            var religionExists = await _context.ReligionMasters
                .AnyAsync(r => r.ReligionId == dto.ReligionId && r.IsActive);

            if (!religionExists)
            {
                return BadRequest(new { message = "Selected religion does not exist or is inactive" });
            }

            var trimmedName = dto.CasteName.Trim();
            var trimmedCode = dto.CasteCode.Trim();

            var duplicateExists = await _context.CasteMasters.AnyAsync(c =>
                c.CasteId != id &&
                (c.CasteCode.ToLower() == trimmedCode.ToLower() ||
                 (c.ReligionId == dto.ReligionId && c.CasteName.ToLower() == trimmedName.ToLower())));

            if (duplicateExists)
            {
                return Conflict(new { message = "A caste with the same code, or the same name under this religion, already exists" });
            }

            caste.ReligionId = dto.ReligionId;
            caste.CasteCategory = dto.CasteCategory.Trim();
            caste.CasteName = trimmedName;
            caste.ReservationCategory = dto.ReservationCategory.Trim();
            caste.CasteCode = trimmedCode;
            caste.IsActive = dto.IsActive;
            caste.ModifiedBy = dto.ModifiedBy;
            caste.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(caste);
        }

        // DELETE: api/masters/CasteMaster/5 (soft delete)
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCaste(int id, [FromQuery] long modifiedBy)
        {
            var caste = await _context.CasteMasters.FindAsync(id);

            if (caste == null)
            {
                return NotFound(new { message = $"Caste with ID {id} not found" });
            }

            caste.IsActive = false;
            caste.ModifiedBy = modifiedBy;
            caste.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Caste deleted successfully" });
        }
    }
}