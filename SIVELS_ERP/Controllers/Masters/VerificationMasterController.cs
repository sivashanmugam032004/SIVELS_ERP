using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VerificationMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<VerificationMasterController> _logger;

        public VerificationMasterController(ApplicationDbContext context, ILogger<VerificationMasterController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/VerificationMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VerificationMasterDto>>> GetAllVerifications()
        {
            var verificationList = await _context.VerificationMasters
                .AsNoTracking()
                .Select(v => new VerificationMasterDto
                {
                    VerificationId = v.VerificationId,
                    VerificationCode = v.VerificationCode,
                    VerificationName = v.VerificationName,
                    CreatedBy = v.CreatedBy,
                    CreatedAt = v.CreatedAt,
                    ModifiedBy = v.ModifiedBy,
                    ModifiedAt = v.ModifiedAt
                })
                .ToListAsync();

            return Ok(verificationList);
        }

        // GET: api/VerificationMaster/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<VerificationMasterDto>> GetVerificationById(long id)
        {
            var verification = await _context.VerificationMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.VerificationId == id);

            if (verification == null)
            {
                return NotFound(new { Message = $"Verification with Id {id} not found." });
            }

            var verificationDto = new VerificationMasterDto
            {
                VerificationId = verification.VerificationId,
                VerificationCode = verification.VerificationCode,
                VerificationName = verification.VerificationName,
                CreatedBy = verification.CreatedBy,
                CreatedAt = verification.CreatedAt,
                ModifiedBy = verification.ModifiedBy,
                ModifiedAt = verification.ModifiedAt
            };

            return Ok(verificationDto);
        }

        // POST: api/VerificationMaster
        [HttpPost]
        public async Task<ActionResult<VerificationMasterDto>> CreateVerification([FromBody] VerificationMasterDto verificationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateCode = await _context.VerificationMasters
                .AsNoTracking()
                .AnyAsync(v => v.VerificationCode == verificationDto.VerificationCode);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"VerificationCode '{verificationDto.VerificationCode}' already exists." });
            }

            var newVerification = new VerificationMaster
            {
                VerificationCode = verificationDto.VerificationCode.Trim(),
                VerificationName = verificationDto.VerificationName.Trim(),
                CreatedBy = verificationDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.VerificationMasters.Add(newVerification);
            await _context.SaveChangesAsync();

            verificationDto.VerificationId = newVerification.VerificationId;
            verificationDto.CreatedAt = newVerification.CreatedAt;

            return CreatedAtAction(nameof(GetVerificationById), new { id = newVerification.VerificationId }, verificationDto);
        }

        // PUT: api/VerificationMaster/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateVerification(long id, [FromBody] VerificationMasterDto verificationDto)
        {
            if (id != verificationDto.VerificationId)
            {
                return BadRequest(new { Message = "VerificationId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingVerification = await _context.VerificationMasters.FirstOrDefaultAsync(v => v.VerificationId == id);

            if (existingVerification == null)
            {
                return NotFound(new { Message = $"Verification with Id {id} not found." });
            }

            var isDuplicateCode = await _context.VerificationMasters
                .AsNoTracking()
                .AnyAsync(v => v.VerificationCode == verificationDto.VerificationCode && v.VerificationId != id);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"VerificationCode '{verificationDto.VerificationCode}' already exists." });
            }

            existingVerification.VerificationCode = verificationDto.VerificationCode.Trim();
            existingVerification.VerificationName = verificationDto.VerificationName.Trim();
            existingVerification.ModifiedBy = verificationDto.ModifiedBy;
            existingVerification.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/VerificationMaster/5 (hard delete)
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteVerification(long id)
        {
            var verification = await _context.VerificationMasters.FirstOrDefaultAsync(v => v.VerificationId == id);

            if (verification == null)
            {
                return NotFound(new { Message = $"Verification with Id {id} not found." });
            }

            _context.VerificationMasters.Remove(verification);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}