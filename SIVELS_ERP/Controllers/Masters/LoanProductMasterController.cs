using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanProductMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LoanProductMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LoanProductMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanProductMasterDto>>> GetAll()
        {
            var products = await _context.LoanProductMasters
                .Include(p => p.LoanType)
                .OrderBy(p => p.ProductName)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/LoanProductMaster/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<LoanProductMasterDto>> GetById(long id)
        {
            var product = await _context.LoanProductMasters
                .Include(p => p.LoanType)
                .FirstOrDefaultAsync(p => p.LoanProductId == id);

            if (product == null)
            {
                return NotFound(new { message = $"Loan product with Id {id} not found." });
            }

            return Ok(MapToDto(product));
        }

        // POST: api/LoanProductMaster
        [HttpPost]
        public async Task<ActionResult<LoanProductMasterDto>> Create([FromBody] LoanProductMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var loanTypeExists = await _context.LoanTypeMasters.AnyAsync(l => l.LoanTypeId == dto.LoanTypeId);
            if (!loanTypeExists)
            {
                return BadRequest(new { message = "The specified loan type does not exist." });
            }

            var codeExists = await _context.LoanProductMasters
                .AnyAsync(p => p.ProductCode.ToLower() == dto.ProductCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A loan product with this code already exists." });
            }

            var entity = new LoanProductMaster
            {
                LoanTypeId = dto.LoanTypeId,
                ProductCode = dto.ProductCode.Trim(),
                ProductName = dto.ProductName.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.Now
            };

            _context.LoanProductMasters.Add(entity);
            await _context.SaveChangesAsync();

            await _context.Entry(entity).Reference(p => p.LoanType).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.LoanProductId }, MapToDto(entity));
        }

        // PUT: api/LoanProductMaster/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] LoanProductMasterDto dto)
        {
            if (id != dto.LoanProductId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.LoanProductMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Loan product with Id {id} not found." });
            }

            var loanTypeExists = await _context.LoanTypeMasters.AnyAsync(l => l.LoanTypeId == dto.LoanTypeId);
            if (!loanTypeExists)
            {
                return BadRequest(new { message = "The specified loan type does not exist." });
            }

            var codeExists = await _context.LoanProductMasters
                .AnyAsync(p => p.LoanProductId != id &&
                               p.ProductCode.ToLower() == dto.ProductCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A loan product with this code already exists." });
            }

            entity.LoanTypeId = dto.LoanTypeId;
            entity.ProductCode = dto.ProductCode.Trim();
            entity.ProductName = dto.ProductName.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            await _context.Entry(entity).Reference(p => p.LoanType).LoadAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/LoanProductMaster/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var entity = await _context.LoanProductMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Loan product with Id {id} not found." });
            }

            _context.LoanProductMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Loan product deleted successfully." });
        }

        private static LoanProductMasterDto MapToDto(LoanProductMaster entity)
        {
            return new LoanProductMasterDto
            {
                LoanProductId = entity.LoanProductId,
                LoanTypeId = entity.LoanTypeId,
                LoanTypeName = entity.LoanType?.TypeName,
                ProductCode = entity.ProductCode,
                ProductName = entity.ProductName,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };
        }
    }
}