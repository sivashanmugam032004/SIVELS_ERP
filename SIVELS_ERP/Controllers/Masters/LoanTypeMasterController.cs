using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanTypeMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LoanTypeMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LoanTypeMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanTypeMasterDto>>> GetAll()
        {
            var loanTypes = await _context.LoanTypeMasters
                .OrderBy(l => l.TypeName)
                .Select(l => MapToDto(l))
                .ToListAsync();

            return Ok(loanTypes);
        }

        // GET: api/LoanTypeMaster/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<LoanTypeMasterDto>> GetById(long id)
        {
            var loanType = await _context.LoanTypeMasters.FindAsync(id);

            if (loanType == null)
            {
                return NotFound(new { message = $"Loan type with Id {id} not found." });
            }

            return Ok(MapToDto(loanType));
        }

        // POST: api/LoanTypeMaster
        [HttpPost]
        public async Task<ActionResult<LoanTypeMasterDto>> Create([FromBody] LoanTypeMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var codeExists = await _context.LoanTypeMasters
                .AnyAsync(l => l.TypeCode.ToLower() == dto.TypeCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A loan type with this code already exists." });
            }

            var entity = new LoanTypeMaster
            {
                TypeCode = dto.TypeCode.Trim(),
                TypeName = dto.TypeName.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.Now
            };

            _context.LoanTypeMasters.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.LoanTypeId }, MapToDto(entity));
        }

        // PUT: api/LoanTypeMaster/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] LoanTypeMasterDto dto)
        {
            if (id != dto.LoanTypeId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.LoanTypeMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Loan type with Id {id} not found." });
            }

            var codeExists = await _context.LoanTypeMasters
                .AnyAsync(l => l.LoanTypeId != id &&
                               l.TypeCode.ToLower() == dto.TypeCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A loan type with this code already exists." });
            }

            entity.TypeCode = dto.TypeCode.Trim();
            entity.TypeName = dto.TypeName.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/LoanTypeMaster/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var entity = await _context.LoanTypeMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Loan type with Id {id} not found." });
            }

            var hasProducts = await _context.LoanProductMasters.AnyAsync(p => p.LoanTypeId == id);
            if (hasProducts)
            {
                return Conflict(new { message = "Cannot delete this loan type because loan products are linked to it." });
            }

            _context.LoanTypeMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Loan type deleted successfully." });
        }

        private static LoanTypeMasterDto MapToDto(LoanTypeMaster entity)
        {
            return new LoanTypeMasterDto
            {
                LoanTypeId = entity.LoanTypeId,
                TypeCode = entity.TypeCode,
                TypeName = entity.TypeName,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };
        }
    }
}