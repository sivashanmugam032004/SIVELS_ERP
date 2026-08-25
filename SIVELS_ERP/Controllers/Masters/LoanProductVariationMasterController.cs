using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.RM;
using SIVELS_ERP.DTOs.RM;

namespace SIVELS_ERP.Controllers.RM
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanProductVariationMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LoanProductVariationMasterController> _logger;

        public LoanProductVariationMasterController(ApplicationDbContext context, ILogger<LoanProductVariationMasterController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/LoanProductVariationMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanProductVariationMasterDto>>> GetAll()
        {
            var list = await _context.LoanProductVariationMasters
                .AsNoTracking()
                .Select(v => new LoanProductVariationMasterDto
                {
                    LoanProductVariationId = v.LoanProductVariationId,
                    LoanProductId = v.LoanProductId,
                    VariationCode = v.VariationCode,
                    VariationName = v.VariationName,
                    IsActive = v.IsActive,
                    CreatedBy = v.CreatedBy,
                    CreatedAt = v.CreatedAt,
                    ModifiedBy = v.ModifiedBy,
                    ModifiedAt = v.ModifiedAt
                })
                .ToListAsync();

            var loanProductIds = list.Select(x => x.LoanProductId).Distinct().ToList();
            var loanProducts = await _context.LoanProductMasters
                .AsNoTracking()
                .Where(lp => loanProductIds.Contains(lp.LoanProductId))
                .ToDictionaryAsync(lp => lp.LoanProductId, lp => lp.ProductName);

            foreach (var item in list)
            {
                item.LoanProductName = loanProducts.TryGetValue(item.LoanProductId, out var name) ? name : null;
            }

            return Ok(list);
        }

        // GET: api/LoanProductVariationMaster/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<LoanProductVariationMasterDto>> GetById(int id)
        {
            var entity = await _context.LoanProductVariationMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.LoanProductVariationId == id);

            if (entity == null)
            {
                return NotFound(new { Message = $"LoanProductVariation with Id {id} not found." });
            }

            var loanProduct = await _context.LoanProductMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(lp => lp.LoanProductId == entity.LoanProductId);

            var dto = new LoanProductVariationMasterDto
            {
                LoanProductVariationId = entity.LoanProductVariationId,
                LoanProductId = entity.LoanProductId,
                VariationCode = entity.VariationCode,
                VariationName = entity.VariationName,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt,
                LoanProductName = loanProduct?.ProductName
            };

            return Ok(dto);
        }

        // GET: api/LoanProductVariationMaster/byproduct/5
        [HttpGet("byproduct/{loanProductId:long}")]
        public async Task<ActionResult<IEnumerable<LoanProductVariationMasterDto>>> GetByProduct(long loanProductId)
        {
            var list = await _context.LoanProductVariationMasters
                .AsNoTracking()
                .Where(v => v.LoanProductId == loanProductId)
                .Select(v => new LoanProductVariationMasterDto
                {
                    LoanProductVariationId = v.LoanProductVariationId,
                    LoanProductId = v.LoanProductId,
                    VariationCode = v.VariationCode,
                    VariationName = v.VariationName,
                    IsActive = v.IsActive,
                    CreatedBy = v.CreatedBy,
                    CreatedAt = v.CreatedAt,
                    ModifiedBy = v.ModifiedBy,
                    ModifiedAt = v.ModifiedAt
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST: api/LoanProductVariationMaster
        [HttpPost]
        public async Task<ActionResult<LoanProductVariationMasterDto>> Create([FromBody] LoanProductVariationMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var loanProductExists = await _context.LoanProductMasters
                .AsNoTracking()
                .AnyAsync(lp => lp.LoanProductId == dto.LoanProductId);

            if (!loanProductExists)
            {
                return BadRequest(new { Message = $"LoanProductId {dto.LoanProductId} does not exist." });
            }

            var isDuplicateCode = await _context.LoanProductVariationMasters
                .AsNoTracking()
                .AnyAsync(v => v.VariationCode == dto.VariationCode && v.LoanProductId == dto.LoanProductId);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"VariationCode '{dto.VariationCode}' already exists for this loan product." });
            }

            var newEntity = new LoanProductVariationMaster
            {
                LoanProductId = dto.LoanProductId,
                VariationCode = dto.VariationCode.Trim(),
                VariationName = dto.VariationName.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.Now,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.LoanProductVariationMasters.Add(newEntity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newEntity.LoanProductVariationId },
                new LoanProductVariationMasterDto
                {
                    LoanProductVariationId = newEntity.LoanProductVariationId,
                    LoanProductId = newEntity.LoanProductId,
                    VariationCode = newEntity.VariationCode,
                    VariationName = newEntity.VariationName,
                    IsActive = newEntity.IsActive,
                    CreatedBy = newEntity.CreatedBy,
                    CreatedAt = newEntity.CreatedAt
                });
        }

        // PUT: api/LoanProductVariationMaster/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] LoanProductVariationMasterDto dto)
        {
            if (id != dto.LoanProductVariationId)
            {
                return BadRequest(new { Message = "LoanProductVariationId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEntity = await _context.LoanProductVariationMasters
                .FirstOrDefaultAsync(v => v.LoanProductVariationId == id);

            if (existingEntity == null)
            {
                return NotFound(new { Message = $"LoanProductVariation with Id {id} not found." });
            }

            var loanProductExists = await _context.LoanProductMasters
                .AsNoTracking()
                .AnyAsync(lp => lp.LoanProductId == dto.LoanProductId);

            if (!loanProductExists)
            {
                return BadRequest(new { Message = $"LoanProductId {dto.LoanProductId} does not exist." });
            }

            var isDuplicateCode = await _context.LoanProductVariationMasters
                .AsNoTracking()
                .AnyAsync(v => v.VariationCode == dto.VariationCode
                               && v.LoanProductId == dto.LoanProductId
                               && v.LoanProductVariationId != id);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"VariationCode '{dto.VariationCode}' already exists for this loan product." });
            }

            existingEntity.LoanProductId = dto.LoanProductId;
            existingEntity.VariationCode = dto.VariationCode.Trim();
            existingEntity.VariationName = dto.VariationName.Trim();
            existingEntity.IsActive = dto.IsActive;
            existingEntity.ModifiedBy = dto.ModifiedBy;
            existingEntity.ModifiedAt = DateTime.Now;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/LoanProductVariationMaster/5 (hard delete)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.LoanProductVariationMasters
                .FirstOrDefaultAsync(v => v.LoanProductVariationId == id);

            if (entity == null)
            {
                return NotFound(new { Message = $"LoanProductVariation with Id {id} not found." });
            }

            _context.LoanProductVariationMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}