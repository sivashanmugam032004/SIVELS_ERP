using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class TitleMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TitleMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/TitleMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TitleMasterDto>>> GetAll()
        {
            var titles = await _context.TitleMasters
                .OrderBy(t => t.TitleName)
                .Select(t => MapToDto(t))
                .ToListAsync();

            return Ok(titles);
        }

        // GET: api/TitleMaster/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TitleMasterDto>> GetById(int id)
        {
            var title = await _context.TitleMasters.FindAsync(id);

            if (title == null)
            {
                return NotFound(new { message = $"Title with Id {id} not found." });
            }

            return Ok(MapToDto(title));
        }

        // POST: api/TitleMaster
        [HttpPost]
        public async Task<ActionResult<TitleMasterDto>> Create([FromBody] TitleMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nameExists = await _context.TitleMasters
                .AnyAsync(t => t.TitleName.ToLower() == dto.TitleName.Trim().ToLower());

            if (nameExists)
            {
                return Conflict(new { message = "A title with this name already exists." });
            }

            var entity = new TitleMaster
            {
                TitleName = dto.TitleName.Trim(),
                TitleCode = string.IsNullOrWhiteSpace(dto.TitleCode) ? null : dto.TitleCode.Trim(),
                CreatedBy = dto.CreatedBy,
                CreatedDate = DateTime.Now,
                IsActive = dto.IsActive
            };

            _context.TitleMasters.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.TitleID }, MapToDto(entity));
        }

        // PUT: api/TitleMaster/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TitleMasterDto dto)
        {
            if (id != dto.TitleID)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.TitleMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Title with Id {id} not found." });
            }

            var nameExists = await _context.TitleMasters
                .AnyAsync(t => t.TitleID != id &&
                               t.TitleName.ToLower() == dto.TitleName.Trim().ToLower());

            if (nameExists)
            {
                return Conflict(new { message = "A title with this name already exists." });
            }

            entity.TitleName = dto.TitleName.Trim();
            entity.TitleCode = string.IsNullOrWhiteSpace(dto.TitleCode) ? null : dto.TitleCode.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/TitleMaster/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.TitleMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Title with Id {id} not found." });
            }

            _context.TitleMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Title deleted successfully." });
        }

        private static TitleMasterDto MapToDto(TitleMaster entity)
        {
            return new TitleMasterDto
            {
                TitleID = entity.TitleID,
                TitleName = entity.TitleName,
                TitleCode = entity.TitleCode,
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDate = entity.ModifiedDate,
                IsActive = entity.IsActive
            };
        }
    }
}