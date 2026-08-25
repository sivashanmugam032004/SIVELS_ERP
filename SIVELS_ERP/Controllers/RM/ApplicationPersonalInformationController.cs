using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.RM;
using SIVELS_ERP.DTOs.RM;

namespace SIVELS_ERP.Controllers.RM
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationPersonalInformationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ApplicationPersonalInformationController> _logger;

        public ApplicationPersonalInformationController(ApplicationDbContext context, ILogger<ApplicationPersonalInformationController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/ApplicationPersonalInformation
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApplicationPersonalInformationDto>>> GetAll()
        {
            var list = await _context.ApplicationPersonalInformations
                .AsNoTracking()
                .Select(p => new ApplicationPersonalInformationDto
                {
                    PersonalInformationId = p.PersonalInformationId,
                    ApplicationKYCDocumentId = p.ApplicationKYCDocumentId,
                    RelationshipId = p.RelationshipId,
                    TitleId = p.TitleId,
                    FirstName = p.FirstName,
                    MiddleName = p.MiddleName,
                    LastName = p.LastName,
                    FatherSpouseName = p.FatherSpouseName,
                    CasteId = p.CasteId,
                    GenderId = p.GenderId,
                    MaritalStatusId = p.MaritalStatusId,
                    MobileNumber = p.MobileNumber,
                    EmailId = p.EmailId,
                    ReligionId = p.ReligionId,
                    DateOfBirth = p.DateOfBirth,
                    MothersMaidenName = p.MothersMaidenName,
                    CreatedBy = p.CreatedBy,
                    CreatedAt = p.CreatedAt,
                    ModifiedBy = p.ModifiedBy,
                    ModifiedAt = p.ModifiedAt
                })
                .ToListAsync();

            await AttachLookupNamesAsync(list);

            return Ok(list);
        }

        // GET: api/ApplicationPersonalInformation/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApplicationPersonalInformationDto>> GetById(long id)
        {
            var entity = await _context.ApplicationPersonalInformations
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PersonalInformationId == id);

            if (entity == null)
            {
                return NotFound(new { Message = $"PersonalInformation with Id {id} not found." });
            }

            var dto = new ApplicationPersonalInformationDto
            {
                PersonalInformationId = entity.PersonalInformationId,
                ApplicationKYCDocumentId = entity.ApplicationKYCDocumentId,
                RelationshipId = entity.RelationshipId,
                TitleId = entity.TitleId,
                FirstName = entity.FirstName,
                MiddleName = entity.MiddleName,
                LastName = entity.LastName,
                FatherSpouseName = entity.FatherSpouseName,
                CasteId = entity.CasteId,
                GenderId = entity.GenderId,
                MaritalStatusId = entity.MaritalStatusId,
                MobileNumber = entity.MobileNumber,
                EmailId = entity.EmailId,
                ReligionId = entity.ReligionId,
                DateOfBirth = entity.DateOfBirth,
                MothersMaidenName = entity.MothersMaidenName,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };

            var list = new List<ApplicationPersonalInformationDto> { dto };
            await AttachLookupNamesAsync(list);

            return Ok(dto);
        }

        // POST: api/ApplicationPersonalInformation
        [HttpPost]
        public async Task<ActionResult<ApplicationPersonalInformationDto>> Create([FromBody] ApplicationPersonalInformationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var kycExists = await _context.ApplicationKYCDocuments
                .AsNoTracking()
                .AnyAsync(k => k.ApplicationKYCDocumentId == dto.ApplicationKYCDocumentId);

            if (!kycExists)
            {
                return BadRequest(new { Message = $"ApplicationKYCDocumentId {dto.ApplicationKYCDocumentId} does not exist." });
            }

            var relationshipExists = await _context.RelationshipMasters
                .AsNoTracking()
                .AnyAsync(r => r.RelationshipId == dto.RelationshipId);

            if (!relationshipExists)
            {
                return BadRequest(new { Message = $"RelationshipId {dto.RelationshipId} does not exist." });
            }

            var titleExists = await _context.TitleMasters
                .AsNoTracking()
                .AnyAsync(t => t.TitleID == dto.TitleId);

            if (!titleExists)
            {
                return BadRequest(new { Message = $"TitleId {dto.TitleId} does not exist." });
            }

            if (dto.CasteId.HasValue)
            {
                var casteExists = await _context.CasteMasters
                    .AsNoTracking()
                    .AnyAsync(c => c.CasteId == dto.CasteId.Value);

                if (!casteExists)
                {
                    return BadRequest(new { Message = $"CasteId {dto.CasteId} does not exist." });
                }
            }

            var genderExists = await _context.GenderMasters
                .AsNoTracking()
                .AnyAsync(g => g.GenderId == dto.GenderId);

            if (!genderExists)
            {
                return BadRequest(new { Message = $"GenderId {dto.GenderId} does not exist." });
            }

            if (dto.MaritalStatusId.HasValue)
            {
                var maritalStatusExists = await _context.MaritalStatusMasters
                    .AsNoTracking()
                    .AnyAsync(m => m.MaritalStatusId == dto.MaritalStatusId.Value);

                if (!maritalStatusExists)
                {
                    return BadRequest(new { Message = $"MaritalStatusId {dto.MaritalStatusId} does not exist." });
                }
            }

            if (dto.ReligionId.HasValue)
            {
                var religionExists = await _context.ReligionMasters
                    .AsNoTracking()
                    .AnyAsync(r => r.ReligionId == dto.ReligionId.Value);

                if (!religionExists)
                {
                    return BadRequest(new { Message = $"ReligionId {dto.ReligionId} does not exist." });
                }
            }

            long? createdBy = ResolveCurrentUserId() ?? dto.CreatedBy;

            var newEntity = new ApplicationPersonalInformation
            {
                ApplicationKYCDocumentId = dto.ApplicationKYCDocumentId,
                RelationshipId = dto.RelationshipId,
                TitleId = dto.TitleId,
                FirstName = dto.FirstName.Trim(),
                MiddleName = dto.MiddleName?.Trim(),
                LastName = dto.LastName.Trim(),
                FatherSpouseName = dto.FatherSpouseName?.Trim(),
                CasteId = dto.CasteId,
                GenderId = dto.GenderId,
                MaritalStatusId = dto.MaritalStatusId,
                MobileNumber = dto.MobileNumber?.Trim(),
                EmailId = dto.EmailId?.Trim(),
                ReligionId = dto.ReligionId,
                DateOfBirth = dto.DateOfBirth,
                MothersMaidenName = dto.MothersMaidenName?.Trim(),
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.ApplicationPersonalInformations.Add(newEntity);
            await _context.SaveChangesAsync();

            dto.PersonalInformationId = newEntity.PersonalInformationId;
            dto.CreatedBy = newEntity.CreatedBy;
            dto.CreatedAt = newEntity.CreatedAt;

            return CreatedAtAction(nameof(GetById), new { id = newEntity.PersonalInformationId }, dto);
        }

        // PUT: api/ApplicationPersonalInformation/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] ApplicationPersonalInformationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEntity = await _context.ApplicationPersonalInformations
                .FirstOrDefaultAsync(p => p.PersonalInformationId == id);

            if (existingEntity == null)
            {
                return NotFound(new { Message = $"PersonalInformation with Id {id} not found." });
            }

            var kycExists = await _context.ApplicationKYCDocuments
                .AsNoTracking()
                .AnyAsync(k => k.ApplicationKYCDocumentId == dto.ApplicationKYCDocumentId);

            if (!kycExists)
            {
                return BadRequest(new { Message = $"ApplicationKYCDocumentId {dto.ApplicationKYCDocumentId} does not exist." });
            }

            var relationshipExists = await _context.RelationshipMasters
                .AsNoTracking()
                .AnyAsync(r => r.RelationshipId == dto.RelationshipId);

            if (!relationshipExists)
            {
                return BadRequest(new { Message = $"RelationshipId {dto.RelationshipId} does not exist." });
            }

            var titleExists = await _context.TitleMasters
                .AsNoTracking()
                .AnyAsync(t => t.TitleID == dto.TitleId);

            if (!titleExists)
            {
                return BadRequest(new { Message = $"TitleId {dto.TitleId} does not exist." });
            }

            if (dto.CasteId.HasValue)
            {
                var casteExists = await _context.CasteMasters
                    .AsNoTracking()
                    .AnyAsync(c => c.CasteId == dto.CasteId.Value);

                if (!casteExists)
                {
                    return BadRequest(new { Message = $"CasteId {dto.CasteId} does not exist." });
                }
            }

            var genderExists = await _context.GenderMasters
                .AsNoTracking()
                .AnyAsync(g => g.GenderId == dto.GenderId);

            if (!genderExists)
            {
                return BadRequest(new { Message = $"GenderId {dto.GenderId} does not exist." });
            }

            if (dto.MaritalStatusId.HasValue)
            {
                var maritalStatusExists = await _context.MaritalStatusMasters
                    .AsNoTracking()
                    .AnyAsync(m => m.MaritalStatusId == dto.MaritalStatusId.Value);

                if (!maritalStatusExists)
                {
                    return BadRequest(new { Message = $"MaritalStatusId {dto.MaritalStatusId} does not exist." });
                }
            }

            if (dto.ReligionId.HasValue)
            {
                var religionExists = await _context.ReligionMasters
                    .AsNoTracking()
                    .AnyAsync(r => r.ReligionId == dto.ReligionId.Value);

                if (!religionExists)
                {
                    return BadRequest(new { Message = $"ReligionId {dto.ReligionId} does not exist." });
                }
            }

            // PersonalInformationId, CreatedBy, CreatedAt intentionally never touched here
            existingEntity.ApplicationKYCDocumentId = dto.ApplicationKYCDocumentId;
            existingEntity.RelationshipId = dto.RelationshipId;
            existingEntity.TitleId = dto.TitleId;
            existingEntity.FirstName = dto.FirstName.Trim();
            existingEntity.MiddleName = dto.MiddleName?.Trim();
            existingEntity.LastName = dto.LastName.Trim();
            existingEntity.FatherSpouseName = dto.FatherSpouseName?.Trim();
            existingEntity.CasteId = dto.CasteId;
            existingEntity.GenderId = dto.GenderId;
            existingEntity.MaritalStatusId = dto.MaritalStatusId;
            existingEntity.MobileNumber = dto.MobileNumber?.Trim();
            existingEntity.EmailId = dto.EmailId?.Trim();
            existingEntity.ReligionId = dto.ReligionId;
            existingEntity.DateOfBirth = dto.DateOfBirth;
            existingEntity.MothersMaidenName = dto.MothersMaidenName?.Trim();
            existingEntity.ModifiedBy = ResolveCurrentUserId() ?? dto.ModifiedBy;
            existingEntity.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var resultDto = new ApplicationPersonalInformationDto
            {
                PersonalInformationId = existingEntity.PersonalInformationId,
                ApplicationKYCDocumentId = existingEntity.ApplicationKYCDocumentId,
                RelationshipId = existingEntity.RelationshipId,
                TitleId = existingEntity.TitleId,
                FirstName = existingEntity.FirstName,
                MiddleName = existingEntity.MiddleName,
                LastName = existingEntity.LastName,
                FatherSpouseName = existingEntity.FatherSpouseName,
                CasteId = existingEntity.CasteId,
                GenderId = existingEntity.GenderId,
                MaritalStatusId = existingEntity.MaritalStatusId,
                MobileNumber = existingEntity.MobileNumber,
                EmailId = existingEntity.EmailId,
                ReligionId = existingEntity.ReligionId,
                DateOfBirth = existingEntity.DateOfBirth,
                MothersMaidenName = existingEntity.MothersMaidenName,
                CreatedBy = existingEntity.CreatedBy,
                CreatedAt = existingEntity.CreatedAt,
                ModifiedBy = existingEntity.ModifiedBy,
                ModifiedAt = existingEntity.ModifiedAt
            };

            return Ok(resultDto);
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

        private async Task AttachLookupNamesAsync(List<ApplicationPersonalInformationDto> list)
        {
            if (list.Count == 0) return;

            var relationshipIds = list.Select(x => x.RelationshipId).Distinct().ToList();
            var titleIds = list.Select(x => x.TitleId).Distinct().ToList();
            var casteIds = list.Where(x => x.CasteId.HasValue).Select(x => x.CasteId!.Value).Distinct().ToList();
            var genderIds = list.Select(x => x.GenderId).Distinct().ToList();
            var maritalStatusIds = list.Where(x => x.MaritalStatusId.HasValue).Select(x => x.MaritalStatusId!.Value).Distinct().ToList();
            var religionIds = list.Where(x => x.ReligionId.HasValue).Select(x => x.ReligionId!.Value).Distinct().ToList();

            var relationships = await _context.RelationshipMasters
                .AsNoTracking()
                .Where(r => relationshipIds.Contains(r.RelationshipId))
                .ToDictionaryAsync(r => r.RelationshipId, r => r.RelationshipName);

            var titles = await _context.TitleMasters
                .AsNoTracking()
                .Where(t => titleIds.Contains(t.TitleID))
                .ToDictionaryAsync(t => t.TitleID, t => t.TitleName);

            var castes = await _context.CasteMasters
                .AsNoTracking()
                .Where(c => casteIds.Contains(c.CasteId))
                .ToDictionaryAsync(c => c.CasteId, c => c.CasteName);

            var genders = await _context.GenderMasters
                .AsNoTracking()
                .Where(g => genderIds.Contains(g.GenderId))
                .ToDictionaryAsync(g => g.GenderId, g => g.GenderName);

            var maritalStatuses = await _context.MaritalStatusMasters
                .AsNoTracking()
                .Where(m => maritalStatusIds.Contains(m.MaritalStatusId))
                .ToDictionaryAsync(m => m.MaritalStatusId, m => m.MaritalStatusName);

            var religions = await _context.ReligionMasters
                .AsNoTracking()
                .Where(r => religionIds.Contains(r.ReligionId))
                .ToDictionaryAsync(r => r.ReligionId, r => r.ReligionName);

            foreach (var item in list)
            {
                item.RelationshipName = relationships.TryGetValue(item.RelationshipId, out var rn) ? rn : null;
                item.TitleName = titles.TryGetValue(item.TitleId, out var tn) ? tn : null;
                item.CasteName = item.CasteId.HasValue && castes.TryGetValue(item.CasteId.Value, out var cn) ? cn : null;
                item.GenderName = genders.TryGetValue(item.GenderId, out var gn) ? gn : null;
                item.MaritalStatusName = item.MaritalStatusId.HasValue && maritalStatuses.TryGetValue(item.MaritalStatusId.Value, out var mn) ? mn : null;
                item.ReligionName = item.ReligionId.HasValue && religions.TryGetValue(item.ReligionId.Value, out var reln) ? reln : null;
            }
        }
    }
}