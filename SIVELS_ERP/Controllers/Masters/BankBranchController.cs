using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankBranchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BankBranchController> _logger;

        public BankBranchController(ApplicationDbContext context, ILogger<BankBranchController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/BankBranch
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BankBranchDto>>> GetAllBankBranches()
        {
            var branchList = await _context.BankBranches
                .AsNoTracking()
                .Select(b => new BankBranchDto
                {
                    BankBranchId = b.BankBranchId,
                    BankId = b.BankId ?? 0,
                    BranchCode = b.BranchCode ?? string.Empty,
                    BranchName = b.BranchName ?? string.Empty,
                    CityId = b.CityId ?? 0,
                    PhoneNo = b.PhoneNo,
                    Email = b.Email,
                    IsActive = b.IsActive ?? false,
                    CreatedBy = b.CreatedBy,
                    CreatedAt = b.CreatedAt,
                    ModifiedBy = b.ModifiedBy,
                    ModifiedAt = b.ModifiedAt
                })
                .ToListAsync();

            return Ok(branchList);
        }

        // GET: api/BankBranch/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BankBranchDto>> GetBankBranchById(int id)
        {
            var branch = await _context.BankBranches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BankBranchId == id);

            if (branch == null)
            {
                return NotFound(new { Message = $"BankBranch with Id {id} not found." });
            }

            var branchDto = new BankBranchDto
            {
                BankBranchId = branch.BankBranchId,
                BankId = branch.BankId ?? 0,
                BranchCode = branch.BranchCode ?? string.Empty,
                BranchName = branch.BranchName ?? string.Empty,
                CityId = branch.CityId ?? 0,
                PhoneNo = branch.PhoneNo,
                Email = branch.Email,
                IsActive = branch.IsActive ?? false,
                CreatedBy = branch.CreatedBy,
                CreatedAt = branch.CreatedAt,
                ModifiedBy = branch.ModifiedBy,
                ModifiedAt = branch.ModifiedAt
            };

            return Ok(branchDto);
        }

        // POST: api/BankBranch
        [HttpPost]
        public async Task<ActionResult<BankBranchDto>> CreateBankBranch([FromBody] BankBranchDto branchDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var bank = await _context.BankMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BankId == branchDto.BankId);

            if (bank == null)
            {
                return BadRequest(new { Message = $"BankId {branchDto.BankId} does not exist." });
            }

            if (!bank.IsActive)
            {
                return BadRequest(new { Message = $"Bank '{bank.BankName}' is inactive. Cannot create a branch under an inactive bank." });
            }

            var isDuplicateBranchCode = await _context.BankBranches
                .AsNoTracking()
                .AnyAsync(b => b.BranchCode == branchDto.BranchCode && b.BankId == branchDto.BankId);

            if (isDuplicateBranchCode)
            {
                return Conflict(new { Message = $"BranchCode '{branchDto.BranchCode}' already exists for this bank." });
            }

            var newBranch = new BankBranch
            {
                BankId = branchDto.BankId,
                BranchCode = branchDto.BranchCode.Trim(),
                BranchName = branchDto.BranchName.Trim(),
                CityId = branchDto.CityId,
                PhoneNo = branchDto.PhoneNo?.Trim(),
                Email = branchDto.Email?.Trim(),
                IsActive = branchDto.IsActive,
                CreatedBy = branchDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.BankBranches.Add(newBranch);
            await _context.SaveChangesAsync();

            branchDto.BankBranchId = newBranch.BankBranchId;
            branchDto.CreatedAt = newBranch.CreatedAt;

            return CreatedAtAction(nameof(GetBankBranchById), new { id = newBranch.BankBranchId }, branchDto);
        }

        // PUT: api/BankBranch/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBankBranch(int id, [FromBody] BankBranchDto branchDto)
        {
            if (id != branchDto.BankBranchId)
            {
                return BadRequest(new { Message = "BankBranchId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingBranch = await _context.BankBranches.FirstOrDefaultAsync(b => b.BankBranchId == id);

            if (existingBranch == null)
            {
                return NotFound(new { Message = $"BankBranch with Id {id} not found." });
            }

            var bank = await _context.BankMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BankId == branchDto.BankId);

            if (bank == null)
            {
                return BadRequest(new { Message = $"BankId {branchDto.BankId} does not exist." });
            }

            if (!bank.IsActive)
            {
                return BadRequest(new { Message = $"Bank '{bank.BankName}' is inactive. Cannot assign a branch to an inactive bank." });
            }

            var isDuplicateBranchCode = await _context.BankBranches
                .AsNoTracking()
                .AnyAsync(b => b.BranchCode == branchDto.BranchCode
                               && b.BankId == branchDto.BankId
                               && b.BankBranchId != id);

            if (isDuplicateBranchCode)
            {
                return Conflict(new { Message = $"BranchCode '{branchDto.BranchCode}' already exists for this bank." });
            }

            existingBranch.BankId = branchDto.BankId;
            existingBranch.BranchCode = branchDto.BranchCode.Trim();
            existingBranch.BranchName = branchDto.BranchName.Trim();
            existingBranch.CityId = branchDto.CityId;
            existingBranch.PhoneNo = branchDto.PhoneNo?.Trim();
            existingBranch.Email = branchDto.Email?.Trim();
            existingBranch.IsActive = branchDto.IsActive;
            existingBranch.ModifiedBy = branchDto.ModifiedBy;
            existingBranch.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var stillExists = await _context.BankBranches.AnyAsync(b => b.BankBranchId == id);
                if (!stillExists)
                {
                    return NotFound(new { Message = $"BankBranch with Id {id} not found." });
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/BankBranch/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBankBranch(int id)
        {
            var branch = await _context.BankBranches.FirstOrDefaultAsync(b => b.BankBranchId == id);

            if (branch == null)
            {
                return NotFound(new { Message = $"BankBranch with Id {id} not found." });
            }

            _context.BankBranches.Remove(branch);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}