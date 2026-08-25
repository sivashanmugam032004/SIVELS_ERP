using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanTransactionTypeMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LoanTransactionTypeMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LoanTransactionTypeMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanTransactionTypeMasterDto>>> GetAll()
        {
            var transactionTypes = await _context.LoanTransactionTypeMasters
                .OrderBy(t => t.TransactionTypeName)
                .Select(t => MapToDto(t))
                .ToListAsync();

            return Ok(transactionTypes);
        }

        // GET: api/LoanTransactionTypeMaster/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<LoanTransactionTypeMasterDto>> GetById(long id)
        {
            var transactionType = await _context.LoanTransactionTypeMasters.FindAsync(id);

            if (transactionType == null)
            {
                return NotFound(new { message = $"Loan transaction type with Id {id} not found." });
            }

            return Ok(MapToDto(transactionType));
        }

        // POST: api/LoanTransactionTypeMaster
        [HttpPost]
        public async Task<ActionResult<LoanTransactionTypeMasterDto>> Create([FromBody] LoanTransactionTypeMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var codeExists = await _context.LoanTransactionTypeMasters
                .AnyAsync(t => t.TransactionTypeCode.ToLower() == dto.TransactionTypeCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A loan transaction type with this code already exists." });
            }

            var entity = new LoanTransactionTypeMaster
            {
                TransactionTypeCode = dto.TransactionTypeCode.Trim(),
                TransactionTypeName = dto.TransactionTypeName.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.Now
            };

            _context.LoanTransactionTypeMasters.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.LoanTransactionTypeId }, MapToDto(entity));
        }

        // PUT: api/LoanTransactionTypeMaster/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] LoanTransactionTypeMasterDto dto)
        {
            if (id != dto.LoanTransactionTypeId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.LoanTransactionTypeMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Loan transaction type with Id {id} not found." });
            }

            var codeExists = await _context.LoanTransactionTypeMasters
                .AnyAsync(t => t.LoanTransactionTypeId != id &&
                               t.TransactionTypeCode.ToLower() == dto.TransactionTypeCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A loan transaction type with this code already exists." });
            }

            entity.TransactionTypeCode = dto.TransactionTypeCode.Trim();
            entity.TransactionTypeName = dto.TransactionTypeName.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/LoanTransactionTypeMaster/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var entity = await _context.LoanTransactionTypeMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Loan transaction type with Id {id} not found." });
            }

            _context.LoanTransactionTypeMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Loan transaction type deleted successfully." });
        }

        private static LoanTransactionTypeMasterDto MapToDto(LoanTransactionTypeMaster entity)
        {
            return new LoanTransactionTypeMasterDto
            {
                LoanTransactionTypeId = entity.LoanTransactionTypeId,
                TransactionTypeCode = entity.TransactionTypeCode,
                TransactionTypeName = entity.TransactionTypeName,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };
        }
    }
}