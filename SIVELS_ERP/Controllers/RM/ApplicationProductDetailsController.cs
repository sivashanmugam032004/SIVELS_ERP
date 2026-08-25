using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.RM;
using SIVELS_ERP.DTOs.RM;

namespace SIVELS_ERP.Controllers.RM
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationProductDetailsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ApplicationProductDetailsController> _logger;

        public ApplicationProductDetailsController(ApplicationDbContext context, ILogger<ApplicationProductDetailsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/ApplicationProductDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApplicationProductDetailsDto>>> GetAll()
        {
            var list = await _context.ApplicationProductDetails
                .AsNoTracking()
                .Select(a => new ApplicationProductDetailsDto
                {
                    ApplicationProductDetailsId = a.ApplicationProductDetailsId,
                    AgentId = a.AgentId,
                    SourcingChannelId = a.SourcingChannelId,
                    LoanProductId = a.LoanProductId,
                    LoanProductVariationId = a.LoanProductVariationId,
                    LoanTransactionTypeId = a.LoanTransactionTypeId,
                    LoanPurposeId = a.LoanPurposeId,
                    LoanAmount = a.LoanAmount,
                    LoanTenure = a.LoanTenure,
                    InterestTypeId = a.InterestTypeId,
                    ROI = a.ROI,
                    DistanceFromBranch = a.DistanceFromBranch,
                    NoOfCoApplicants = a.NoOfCoApplicants,
                    CreatedBy = a.CreatedBy,
                    CreatedAt = a.CreatedAt,
                    ModifiedBy = a.ModifiedBy,
                    ModifiedAt = a.ModifiedAt
                })
                .ToListAsync();

            await AttachLookupNamesAsync(list);

            return Ok(list);
        }

        // GET: api/ApplicationProductDetails/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApplicationProductDetailsDto>> GetById(long id)
        {
            var entity = await _context.ApplicationProductDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.ApplicationProductDetailsId == id);

            if (entity == null)
            {
                return NotFound(new { Message = $"ApplicationProductDetails with Id {id} not found." });
            }

            var dto = new ApplicationProductDetailsDto
            {
                ApplicationProductDetailsId = entity.ApplicationProductDetailsId,
                AgentId = entity.AgentId,
                SourcingChannelId = entity.SourcingChannelId,
                LoanProductId = entity.LoanProductId,
                LoanProductVariationId = entity.LoanProductVariationId,
                LoanTransactionTypeId = entity.LoanTransactionTypeId,
                LoanPurposeId = entity.LoanPurposeId,
                LoanAmount = entity.LoanAmount,
                LoanTenure = entity.LoanTenure,
                InterestTypeId = entity.InterestTypeId,
                ROI = entity.ROI,
                DistanceFromBranch = entity.DistanceFromBranch,
                NoOfCoApplicants = entity.NoOfCoApplicants,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };

            var list = new List<ApplicationProductDetailsDto> { dto };
            await AttachLookupNamesAsync(list);

            return Ok(dto);
        }

        // POST: api/ApplicationProductDetails
        [HttpPost]
        public async Task<ActionResult<ApplicationProductDetailsDto>> Create([FromBody] ApplicationProductDetailsDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var agent = await _context.AgentMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AgentId == dto.AgentId);

            if (agent == null)
            {
                return BadRequest(new { Message = $"AgentId {dto.AgentId} does not exist." });
            }

            if (!agent.IsActive)
            {
                return BadRequest(new { Message = $"Agent '{agent.FullName}' is inactive." });
            }

            var sourcingChannelExists = await _context.SourcingChannelMasters
                .AsNoTracking()
                .AnyAsync(s => s.SourcingChannelId == dto.SourcingChannelId);

            if (!sourcingChannelExists)
            {
                return BadRequest(new { Message = $"SourcingChannelId {dto.SourcingChannelId} does not exist." });
            }

            var loanProductExists = await _context.LoanProductMasters
                .AsNoTracking()
                .AnyAsync(lp => lp.LoanProductId == dto.LoanProductId);

            if (!loanProductExists)
            {
                return BadRequest(new { Message = $"LoanProductId {dto.LoanProductId} does not exist." });
            }

            if (dto.LoanProductVariationId.HasValue)
            {
                var loanProductVariationExists = await _context.LoanProductVariationMasters
                    .AsNoTracking()
                    .AnyAsync(v => v.LoanProductVariationId == dto.LoanProductVariationId.Value);

                if (!loanProductVariationExists)
                {
                    return BadRequest(new { Message = $"LoanProductVariationId {dto.LoanProductVariationId} does not exist." });
                }
            }

            var loanTransactionTypeExists = await _context.LoanTransactionTypeMasters
                .AsNoTracking()
                .AnyAsync(lt => lt.LoanTransactionTypeId == dto.LoanTransactionTypeId);

            if (!loanTransactionTypeExists)
            {
                return BadRequest(new { Message = $"LoanTransactionTypeId {dto.LoanTransactionTypeId} does not exist." });
            }

            var loanPurposeExists = await _context.LoanPurposeMasters
                .AsNoTracking()
                .AnyAsync(lp => lp.LoanPurposeId == dto.LoanPurposeId);

            if (!loanPurposeExists)
            {
                return BadRequest(new { Message = $"LoanPurposeId {dto.LoanPurposeId} does not exist." });
            }

            var interestTypeExists = await _context.InterestTypeMasters
                .AsNoTracking()
                .AnyAsync(it => it.InterestTypeId == dto.InterestTypeId);

            if (!interestTypeExists)
            {
                return BadRequest(new { Message = $"InterestTypeId {dto.InterestTypeId} does not exist." });
            }

            long? createdBy = ResolveCurrentUserId() ?? dto.CreatedBy;

            var newEntity = new ApplicationProductDetails
            {
                AgentId = dto.AgentId,
                SourcingChannelId = dto.SourcingChannelId,
                LoanProductId = dto.LoanProductId,
                LoanProductVariationId = dto.LoanProductVariationId,
                LoanTransactionTypeId = dto.LoanTransactionTypeId,
                LoanPurposeId = dto.LoanPurposeId,
                LoanAmount = dto.LoanAmount,
                LoanTenure = dto.LoanTenure,
                InterestTypeId = dto.InterestTypeId,
                ROI = dto.ROI,
                DistanceFromBranch = dto.DistanceFromBranch,
                NoOfCoApplicants = dto.NoOfCoApplicants,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.ApplicationProductDetails.Add(newEntity);
            await _context.SaveChangesAsync();

            dto.ApplicationProductDetailsId = newEntity.ApplicationProductDetailsId;
            dto.CreatedBy = newEntity.CreatedBy;
            dto.CreatedAt = newEntity.CreatedAt;

            return CreatedAtAction(nameof(GetById), new { id = newEntity.ApplicationProductDetailsId }, dto);
        }

        private long? ResolveCurrentUserId()
        {
            var currentUserIdClaim = User?.FindFirst("UserId")?.Value
                                       ?? User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(currentUserIdClaim) && long.TryParse(currentUserIdClaim, out var authenticatedUserId))
            {
                return authenticatedUserId;
            }

            return null;
        }

        private async Task AttachLookupNamesAsync(List<ApplicationProductDetailsDto> list)
        {
            if (list.Count == 0) return;

            var agentIds = list.Select(x => x.AgentId).Distinct().ToList();
            var sourcingChannelIds = list.Select(x => x.SourcingChannelId).Distinct().ToList();
            var loanProductIds = list.Select(x => x.LoanProductId).Distinct().ToList();
            var loanProductVariationIds = list.Where(x => x.LoanProductVariationId.HasValue).Select(x => x.LoanProductVariationId!.Value).Distinct().ToList();
            var loanTransactionTypeIds = list.Select(x => x.LoanTransactionTypeId).Distinct().ToList();
            var loanPurposeIds = list.Select(x => x.LoanPurposeId).Distinct().ToList();
            var interestTypeIds = list.Select(x => x.InterestTypeId).Distinct().ToList();

            var agents = await _context.AgentMasters
                .AsNoTracking()
                .Where(a => agentIds.Contains(a.AgentId))
                .ToDictionaryAsync(a => a.AgentId, a => a.FullName);

            var sourcingChannels = await _context.SourcingChannelMasters
                .AsNoTracking()
                .Where(s => sourcingChannelIds.Contains(s.SourcingChannelId))
                .ToDictionaryAsync(s => s.SourcingChannelId, s => s.SourcingChannelName);

            var loanProducts = await _context.LoanProductMasters
                .AsNoTracking()
                .Where(lp => loanProductIds.Contains(lp.LoanProductId))
                .ToDictionaryAsync(lp => lp.LoanProductId, lp => lp.ProductName);

            var loanProductVariations = await _context.LoanProductVariationMasters
                .AsNoTracking()
                .Where(v => loanProductVariationIds.Contains(v.LoanProductVariationId))
                .ToDictionaryAsync(v => v.LoanProductVariationId, v => v.VariationName);

            var loanTransactionTypes = await _context.LoanTransactionTypeMasters
                .AsNoTracking()
                .Where(lt => loanTransactionTypeIds.Contains(lt.LoanTransactionTypeId))
                .ToDictionaryAsync(lt => lt.LoanTransactionTypeId, lt => lt.TransactionTypeName);

            var loanPurposes = await _context.LoanPurposeMasters
                .AsNoTracking()
                .Where(lp => loanPurposeIds.Contains(lp.LoanPurposeId))
                .ToDictionaryAsync(lp => lp.LoanPurposeId, lp => lp.PurposeName);

            var interestTypes = await _context.InterestTypeMasters
                .AsNoTracking()
                .Where(it => interestTypeIds.Contains(it.InterestTypeId))
                .ToDictionaryAsync(it => it.InterestTypeId, it => it.InterestTypeName);

            foreach (var item in list)
            {
                item.AgentName = agents.TryGetValue(item.AgentId, out var an) ? an : null;
                item.SourcingChannelName = sourcingChannels.TryGetValue(item.SourcingChannelId, out var sn) ? sn : null;
                item.LoanProductName = loanProducts.TryGetValue(item.LoanProductId, out var lpn) ? lpn : null;
                item.LoanProductVariationName = item.LoanProductVariationId.HasValue && loanProductVariations.TryGetValue(item.LoanProductVariationId.Value, out var lpvn) ? lpvn : null;
                item.LoanTransactionTypeName = loanTransactionTypes.TryGetValue(item.LoanTransactionTypeId, out var ltn) ? ltn : null;
                item.LoanPurposeName = loanPurposes.TryGetValue(item.LoanPurposeId, out var lprn) ? lprn : null;
                item.InterestTypeName = interestTypes.TryGetValue(item.InterestTypeId, out var itn) ? itn : null;
            }
        }


        // PUT: api/ApplicationProductDetails/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] ApplicationProductDetailsDto dto)
        {
            if (id != dto.ApplicationProductDetailsId)
            {
                return BadRequest(new { Message = "ApplicationProductDetailsId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEntity = await _context.ApplicationProductDetails
                .FirstOrDefaultAsync(a => a.ApplicationProductDetailsId == id);

            if (existingEntity == null)
            {
                return NotFound(new { Message = $"ApplicationProductDetails with Id {id} not found." });
            }

            // ---- Validate Agent (must exist and be active) ----
            var agent = await _context.AgentMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AgentId == dto.AgentId);

            if (agent == null)
            {
                return BadRequest(new { Message = $"AgentId {dto.AgentId} does not exist." });
            }

            if (!agent.IsActive)
            {
                return BadRequest(new { Message = $"Agent '{agent.FullName}' is inactive." });
            }

            // ---- Validate SourcingChannel ----
            var sourcingChannelExists = await _context.SourcingChannelMasters
                .AsNoTracking()
                .AnyAsync(s => s.SourcingChannelId == dto.SourcingChannelId);

            if (!sourcingChannelExists)
            {
                return BadRequest(new { Message = $"SourcingChannelId {dto.SourcingChannelId} does not exist." });
            }

            // ---- Validate LoanProduct ----
            var loanProductExists = await _context.LoanProductMasters
                .AsNoTracking()
                .AnyAsync(lp => lp.LoanProductId == dto.LoanProductId);

            if (!loanProductExists)
            {
                return BadRequest(new { Message = $"LoanProductId {dto.LoanProductId} does not exist." });
            }

            // ---- Validate LoanProductVariation (optional) ----
            if (dto.LoanProductVariationId.HasValue)
            {
                var loanProductVariationExists = await _context.LoanProductVariationMasters
                    .AsNoTracking()
                    .AnyAsync(v => v.LoanProductVariationId == dto.LoanProductVariationId.Value);

                if (!loanProductVariationExists)
                {
                    return BadRequest(new { Message = $"LoanProductVariationId {dto.LoanProductVariationId} does not exist." });
                }
            }

            // ---- Validate LoanTransactionType ----
            var loanTransactionTypeExists = await _context.LoanTransactionTypeMasters
                .AsNoTracking()
                .AnyAsync(lt => lt.LoanTransactionTypeId == dto.LoanTransactionTypeId);

            if (!loanTransactionTypeExists)
            {
                return BadRequest(new { Message = $"LoanTransactionTypeId {dto.LoanTransactionTypeId} does not exist." });
            }

            // ---- Validate LoanPurpose ----
            var loanPurposeExists = await _context.LoanPurposeMasters
                .AsNoTracking()
                .AnyAsync(lp => lp.LoanPurposeId == dto.LoanPurposeId);

            if (!loanPurposeExists)
            {
                return BadRequest(new { Message = $"LoanPurposeId {dto.LoanPurposeId} does not exist." });
            }

            // ---- Validate InterestType ----
            var interestTypeExists = await _context.InterestTypeMasters
                .AsNoTracking()
                .AnyAsync(it => it.InterestTypeId == dto.InterestTypeId);

            if (!interestTypeExists)
            {
                return BadRequest(new { Message = $"InterestTypeId {dto.InterestTypeId} does not exist." });
            }

            // ApplicationProductDetailsId, CreatedBy, CreatedAt intentionally never touched here
            existingEntity.AgentId = dto.AgentId;
            existingEntity.SourcingChannelId = dto.SourcingChannelId;
            existingEntity.LoanProductId = dto.LoanProductId;
            existingEntity.LoanProductVariationId = dto.LoanProductVariationId;
            existingEntity.LoanTransactionTypeId = dto.LoanTransactionTypeId;
            existingEntity.LoanPurposeId = dto.LoanPurposeId;
            existingEntity.LoanAmount = dto.LoanAmount;
            existingEntity.LoanTenure = dto.LoanTenure;
            existingEntity.InterestTypeId = dto.InterestTypeId;
            existingEntity.ROI = dto.ROI;
            existingEntity.DistanceFromBranch = dto.DistanceFromBranch;
            existingEntity.NoOfCoApplicants = dto.NoOfCoApplicants;
            existingEntity.ModifiedBy = dto.ModifiedBy;
            existingEntity.ModifiedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var stillExists = await _context.ApplicationProductDetails.AnyAsync(a => a.ApplicationProductDetailsId == id);
                if (!stillExists)
                {
                    return NotFound(new { Message = $"ApplicationProductDetails with Id {id} not found." });
                }
                throw;
            }

            return NoContent();
        }
    }
}