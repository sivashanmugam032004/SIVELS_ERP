// Controllers/Masters/ReligionMasterController.cs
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
    public class ReligionMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReligionMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/masters/ReligionMaster?includeInactive=false
        [HttpGet]
        public async Task<ActionResult> GetAllReligions([FromQuery] bool includeInactive = false)
        {
            var query = _context.ReligionMasters.AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            var religions = await query
                .OrderBy(r => r.ReligionName)
                .Select(r => new ReligionMasterResponseDto
                {
                    ReligionId = r.ReligionId,
                    ReligionName = r.ReligionName,
                    ReligionCode = r.ReligionCode,
                    IsActive = r.IsActive,
                    CreatedBy = r.CreatedBy,
                    CreatedAt = r.CreatedAt,
                    ModifiedBy = r.ModifiedBy,
                    ModifiedAt = r.ModifiedAt
                })
                .ToListAsync();

            return Ok(religions);
        }

        // GET: api/masters/ReligionMaster/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetReligionById(int id)
        {
            var religion = await _context.ReligionMasters.FindAsync(id);

            if (religion == null)
            {
                return NotFound(new { message = $"Religion with ID {id} not found" });
            }

            var result = new ReligionMasterResponseDto
            {
                ReligionId = religion.ReligionId,
                ReligionName = religion.ReligionName,
                ReligionCode = religion.ReligionCode,
                IsActive = religion.IsActive,
                CreatedBy = religion.CreatedBy,
                CreatedAt = religion.CreatedAt,
                ModifiedBy = religion.ModifiedBy,
                ModifiedAt = religion.ModifiedAt
            };

            return Ok(result);
        }

        // POST: api/masters/ReligionMaster
        [HttpPost]
        public async Task<ActionResult> CreateReligion([FromBody] CreateReligionMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var trimmedName = dto.ReligionName.Trim();
            var trimmedCode = dto.ReligionCode.Trim();

            var duplicateExists = await _context.ReligionMasters.AnyAsync(r =>
                r.ReligionName.ToLower() == trimmedName.ToLower() ||
                r.ReligionCode.ToLower() == trimmedCode.ToLower());

            if (duplicateExists)
            {
                return Conflict(new { message = "A religion with the same name or code already exists" });
            }

            var religion = new ReligionMaster
            {
                ReligionName = trimmedName,
                ReligionCode = trimmedCode,
                IsActive = true,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow
            };

            _context.ReligionMasters.Add(religion);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetReligionById), new { id = religion.ReligionId }, religion);
        }

        // PUT: api/masters/ReligionMaster/5
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateReligion(int id, [FromBody] UpdateReligionMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var religion = await _context.ReligionMasters.FindAsync(id);

            if (religion == null)
            {
                return NotFound(new { message = $"Religion with ID {id} not found" });
            }

            var trimmedName = dto.ReligionName.Trim();
            var trimmedCode = dto.ReligionCode.Trim();

            var duplicateExists = await _context.ReligionMasters.AnyAsync(r =>
                r.ReligionId != id &&
                (r.ReligionName.ToLower() == trimmedName.ToLower() ||
                 r.ReligionCode.ToLower() == trimmedCode.ToLower()));

            if (duplicateExists)
            {
                return Conflict(new { message = "A religion with the same name or code already exists" });
            }

            religion.ReligionName = trimmedName;
            religion.ReligionCode = trimmedCode;
            religion.IsActive = dto.IsActive;
            religion.ModifiedBy = dto.ModifiedBy;
            religion.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(religion);
        }

        // DELETE: api/masters/ReligionMaster/5 (soft delete)
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteReligion(int id, [FromQuery] long modifiedBy)
        {
            var religion = await _context.ReligionMasters.FindAsync(id);

            if (religion == null)
            {
                return NotFound(new { message = $"Religion with ID {id} not found" });
            }

            var hasActiveCastes = await _context.CasteMasters
                .AnyAsync(c => c.ReligionId == id && c.IsActive);

            if (hasActiveCastes)
            {
                return Conflict(new { message = "Cannot delete this religion because active caste records reference it" });
            }

            religion.IsActive = false;
            religion.ModifiedBy = modifiedBy;
            religion.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Religion deleted successfully" });
        }
    }
}