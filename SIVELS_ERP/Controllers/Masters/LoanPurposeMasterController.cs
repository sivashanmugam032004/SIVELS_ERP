using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanPurposeMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LoanPurposeMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LoanPurposeMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanPurposeMasterDto>>> GetAll()
        {
            var purposes = await _context.LoanPurposeMasters
                .Include(l => l.LoanProduct)
                .OrderBy(l => l.PurposeName)
                .Select(l => MapToDto(l))
                .ToListAsync();

            return Ok(purposes);
        }

        // GET: api/LoanPurposeMaster/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<LoanPurposeMasterDto>> GetById(long id)
        {
            var purpose = await _context.LoanPurposeMasters
                .Include(l => l.LoanProduct)
                .FirstOrDefaultAsync(l => l.LoanPurposeId == id);

            if (purpose == null)
            {
                return NotFound(new { message = $"Loan purpose with Id {id} not found." });
            }

            return Ok(MapToDto(purpose));
        }

        // GET: api/LoanPurposeMaster/by-product/5
        [HttpGet("by-product/{loanProductId:long}")]
        public async Task<ActionResult<IEnumerable<LoanPurposeMasterDto>>> GetByProduct(long loanProductId)
        {
            var purposes = await _context.LoanPurposeMasters
                .Include(l => l.LoanProduct)
                .Where(l => l.LoanProductId == loanProductId)
                .OrderBy(l => l.PurposeName)
                .Select(l => MapToDto(l))
                .ToListAsync();

            return Ok(purposes);
        }

        // POST: api/LoanPurposeMaster
        [HttpPost]
        public async Task<ActionResult<LoanPurposeMasterDto>> Create([FromBody] LoanPurposeMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var productExists = await _context.LoanProductMasters.AnyAsync(p => p.LoanProductId == dto.LoanProductId);
            if (!productExists)
            {
                return BadRequest(new { message = "The specified loan product does not exist." });
            }

            var codeExists = await _context.LoanPurposeMasters
                .AnyAsync(l => l.PurposeCode.ToLower() == dto.PurposeCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A loan purpose with this code already exists." });
            }

            var entity = new LoanPurposeMaster
            {
                LoanProductId = dto.LoanProductId,
                PurposeCode = dto.PurposeCode.Trim(),
                PurposeName = dto.PurposeName.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.Now
            };

            _context.LoanPurposeMasters.Add(entity);
            await _context.SaveChangesAsync();

            await _context.Entry(entity).Reference(l => l.LoanProduct).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.LoanPurposeId }, MapToDto(entity));
        }

        // PUT: api/LoanPurposeMaster/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] LoanPurposeMasterDto dto)
        {
            if (id != dto.LoanPurposeId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.LoanPurposeMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Loan purpose with Id {id} not found." });
            }

            var productExists = await _context.LoanProductMasters.AnyAsync(p => p.LoanProductId == dto.LoanProductId);
            if (!productExists)
            {
                return BadRequest(new { message = "The specified loan product does not exist." });
            }

            var codeExists = await _context.LoanPurposeMasters
                .AnyAsync(l => l.LoanPurposeId != id &&
                               l.PurposeCode.ToLower() == dto.PurposeCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A loan purpose with this code already exists." });
            }

            entity.LoanProductId = dto.LoanProductId;
            entity.PurposeCode = dto.PurposeCode.Trim();
            entity.PurposeName = dto.PurposeName.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            await _context.Entry(entity).Reference(l => l.LoanProduct).LoadAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/LoanPurposeMaster/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var entity = await _context.LoanPurposeMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Loan purpose with Id {id} not found." });
            }

            _context.LoanPurposeMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Loan purpose deleted successfully." });
        }

        private static LoanPurposeMasterDto MapToDto(LoanPurposeMaster entity)
        {
            return new LoanPurposeMasterDto
            {
                LoanPurposeId = entity.LoanPurposeId,
                LoanProductId = entity.LoanProductId,
                ProductName = entity.LoanProduct?.ProductName,
                PurposeCode = entity.PurposeCode,
                PurposeName = entity.PurposeName,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };
        }
    }
}