using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusRoleMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StatusRoleMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/StatusRoleMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StatusRoleMasterDto>>> GetAll()
        {
            var roles = await _context.StatusRoleMasters
                .OrderBy(r => r.RoleName)
                .Select(r => MapToDto(r))
                .ToListAsync();

            return Ok(roles);
        }

        // GET: api/StatusRoleMaster/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StatusRoleMasterDto>> GetById(int id)
        {
            var role = await _context.StatusRoleMasters.FindAsync(id);

            if (role == null)
            {
                return NotFound(new { message = $"Status role with Id {id} not found." });
            }

            return Ok(MapToDto(role));
        }

        // POST: api/StatusRoleMaster
        [HttpPost]
        public async Task<ActionResult<StatusRoleMasterDto>> Create([FromBody] StatusRoleMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var codeExists = await _context.StatusRoleMasters
                .AnyAsync(r => r.RoleCode.ToLower() == dto.RoleCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A status role with this code already exists." });
            }

            var entity = new StatusRoleMaster
            {
                RoleName = dto.RoleName.Trim(),
                RoleCode = dto.RoleCode.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedDate = DateTime.Now
            };

            _context.StatusRoleMasters.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.StatusRoleId }, MapToDto(entity));
        }

        // PUT: api/StatusRoleMaster/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StatusRoleMasterDto dto)
        {
            if (id != dto.StatusRoleId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.StatusRoleMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Status role with Id {id} not found." });
            }

            var codeExists = await _context.StatusRoleMasters
                .AnyAsync(r => r.StatusRoleId != id &&
                               r.RoleCode.ToLower() == dto.RoleCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A status role with this code already exists." });
            }

            entity.RoleName = dto.RoleName.Trim();
            entity.RoleCode = dto.RoleCode.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/StatusRoleMaster/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.StatusRoleMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Status role with Id {id} not found." });
            }

            _context.StatusRoleMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Status role deleted successfully." });
        }

        private static StatusRoleMasterDto MapToDto(StatusRoleMaster entity)
        {
            return new StatusRoleMasterDto
            {
                StatusRoleId = entity.StatusRoleId,
                RoleName = entity.RoleName,
                RoleCode = entity.RoleCode,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}