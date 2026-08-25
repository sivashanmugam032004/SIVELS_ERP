using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.DTOs.Masters;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [ApiController]
    [Route("api/masters/bank")]
    public class BankMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _databaseContext;

        public BankMasterController(ApplicationDbContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        // GET: api/masters/bank
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BankMasterDto>>> GetAllBanks()
        {
            var bankList = await _databaseContext.BankMasters
                .AsNoTracking()
                .Select(bank => MapToDto(bank))
                .ToListAsync();

            return Ok(bankList);
        }

        // GET: api/masters/bank/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<BankMasterDto>>> GetActiveBanks()
        {
            var activeBanks = await _databaseContext.BankMasters
                .AsNoTracking()
                .Where(bank => bank.IsActive)
                .Select(bank => MapToDto(bank))
                .ToListAsync();

            return Ok(activeBanks);
        }

        // GET: api/masters/bank/{bankId}
        [HttpGet("{bankId:int}")]
        public async Task<ActionResult<BankMasterDto>> GetBankById(int bankId)
        {
            var bank = await _databaseContext.BankMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(entity => entity.BankId == bankId);

            if (bank == null)
            {
                return NotFound(new { message = $"Bank with id {bankId} was not found." });
            }

            return Ok(MapToDto(bank));
        }

        // POST: api/masters/bank
        [HttpPost]
        public async Task<ActionResult<BankMasterDto>> CreateBank([FromBody] BankMasterDto bankMasterDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateBankCode = await _databaseContext.BankMasters
                .AnyAsync(bank => bank.BankCode == bankMasterDto.BankCode);

            if (isDuplicateBankCode)
            {
                return Conflict(new { message = $"Bank code '{bankMasterDto.BankCode}' already exists." });
            }

            var newBank = new BankMaster
            {
                BankCode = bankMasterDto.BankCode,
                BankName = bankMasterDto.BankName,
                RBIBankCode = bankMasterDto.RBIBankCode,
                Website = bankMasterDto.Website,
                IsActive = bankMasterDto.IsActive,
                CreatedBy = bankMasterDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _databaseContext.BankMasters.Add(newBank);
            await _databaseContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBankById), new { bankId = newBank.BankId }, MapToDto(newBank));
        }

        // PUT: api/masters/bank/{bankId}
        [HttpPut("{bankId:int}")]
        public async Task<ActionResult<BankMasterDto>> UpdateBank(int bankId, [FromBody] BankMasterDto bankMasterDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingBank = await _databaseContext.BankMasters
                .FirstOrDefaultAsync(bank => bank.BankId == bankId);

            if (existingBank == null)
            {
                return NotFound(new { message = $"Bank with id {bankId} was not found." });
            }

            var isDuplicateBankCode = await _databaseContext.BankMasters
                .AnyAsync(bank => bank.BankCode == bankMasterDto.BankCode && bank.BankId != bankId);

            if (isDuplicateBankCode)
            {
                return Conflict(new { message = $"Bank code '{bankMasterDto.BankCode}' already exists." });
            }

            existingBank.BankCode = bankMasterDto.BankCode;
            existingBank.BankName = bankMasterDto.BankName;
            existingBank.RBIBankCode = bankMasterDto.RBIBankCode;
            existingBank.Website = bankMasterDto.Website;
            existingBank.IsActive = bankMasterDto.IsActive;
            existingBank.ModifiedBy = bankMasterDto.ModifiedBy;
            existingBank.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            await _databaseContext.SaveChangesAsync();

            return Ok(MapToDto(existingBank));
        }

        // DELETE: api/masters/bank/{bankId}
        [HttpDelete("{bankId:int}")]
        public async Task<IActionResult> DeleteBank(int bankId)
        {
            var existingBank = await _databaseContext.BankMasters
                .FirstOrDefaultAsync(bank => bank.BankId == bankId);

            if (existingBank == null)
            {
                return NotFound(new { message = $"Bank with id {bankId} was not found." });
            }

            _databaseContext.BankMasters.Remove(existingBank);
            await _databaseContext.SaveChangesAsync();

            return NoContent();
        }

        private static BankMasterDto MapToDto(BankMaster bank)
        {
            return new BankMasterDto
            {
                BankId = bank.BankId,
                BankCode = bank.BankCode,
                BankName = bank.BankName,
                RBIBankCode = bank.RBIBankCode,
                Website = bank.Website,
                IsActive = bank.IsActive,
                CreatedBy = bank.CreatedBy,
                CreatedAt = bank.CreatedAt,
                ModifiedBy = bank.ModifiedBy,
                ModifiedAt = bank.ModifiedAt
            };
        }
    }
}