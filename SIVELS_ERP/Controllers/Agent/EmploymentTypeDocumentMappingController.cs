using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Agent;
using SIVELS_ERP.Models.Agent.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmploymentTypeDocumentMappingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EmploymentTypeDocumentMappingController> _logger;

        public EmploymentTypeDocumentMappingController(
            ApplicationDbContext context,
            ILogger<EmploymentTypeDocumentMappingController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/EmploymentTypeDocumentMapping
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmploymentTypeDocumentMappingDto>>> GetAllMappings()
        {
            var mappingList = await _context.EmploymentTypeDocumentMappings
                .AsNoTracking()
                .Select(m => new EmploymentTypeDocumentMappingDto
                {
                    EmploymentTypeDocumentMappingId = m.EmploymentTypeDocumentMappingId,
                    EmploymentTypeId = m.EmploymentTypeId,
                    DocumentTypeId = m.DocumentTypeId,
                    IsMandatory = m.IsMandatory,
                    IsActive = m.IsActive,
                    CreatedBy = m.CreatedBy,
                    CreatedAt = m.CreatedAt,
                    ModifiedBy = m.ModifiedBy,
                    ModifiedAt = m.ModifiedAt
                })
                .ToListAsync();

            var employmentTypeIds = mappingList
                .Select(m => m.EmploymentTypeId)
                .Distinct()
                .ToList();

            var documentTypeIds = mappingList
                .Select(m => m.DocumentTypeId)
                .Distinct()
                .ToList();

            var employmentTypes = await _context.EmploymentTypes
                .AsNoTracking()
                .Where(e => employmentTypeIds.Contains(e.EmploymentTypeId))
                .ToDictionaryAsync(
                    e => e.EmploymentTypeId,
                    e => e.EmploymentTypeName);

            var documentTypes = await _context.DocumentTypeMasters
                .AsNoTracking()
                .Where(d => documentTypeIds.Contains(d.DocumentTypeId))
                .ToDictionaryAsync(
                    d => d.DocumentTypeId,
                    d => d.DocumentTypeName);

            foreach (var mapping in mappingList)
            {
                mapping.EmploymentTypeName =
                    employmentTypes.TryGetValue(
                        mapping.EmploymentTypeId,
                        out var empName)
                        ? empName
                        : null;

                mapping.DocumentTypeName =
                    documentTypes.TryGetValue(
                        mapping.DocumentTypeId,
                        out var docName)
                        ? docName
                        : null;
            }

            return Ok(mappingList);
        }

        // GET: api/EmploymentTypeDocumentMapping/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmploymentTypeDocumentMappingDto>> GetMappingById(int id)
        {
            var mapping = await _context.EmploymentTypeDocumentMappings
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    m => m.EmploymentTypeDocumentMappingId == id);

            if (mapping == null)
            {
                return NotFound(new
                {
                    Message = $"Mapping with Id {id} not found."
                });
            }

            var employmentType = await _context.EmploymentTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    e => e.EmploymentTypeId == mapping.EmploymentTypeId);

            var documentType = await _context.DocumentTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    d => d.DocumentTypeId == mapping.DocumentTypeId);

            var mappingDto = new EmploymentTypeDocumentMappingDto
            {
                EmploymentTypeDocumentMappingId =
                    mapping.EmploymentTypeDocumentMappingId,

                EmploymentTypeId =
                    mapping.EmploymentTypeId,

                DocumentTypeId =
                    mapping.DocumentTypeId,

                IsMandatory =
                    mapping.IsMandatory,

                IsActive =
                    mapping.IsActive,

                CreatedBy =
                    mapping.CreatedBy,

                CreatedAt =
                    mapping.CreatedAt,

                ModifiedBy =
                    mapping.ModifiedBy,

                ModifiedAt =
                    mapping.ModifiedAt,

                EmploymentTypeName =
                    employmentType?.EmploymentTypeName,

                DocumentTypeName =
                    documentType?.DocumentTypeName
            };

            return Ok(mappingDto);
        }

        // GET: api/EmploymentTypeDocumentMapping/byemploymenttype/5
        [HttpGet("byemploymenttype/{employmentTypeId:int}")]
        public async Task<ActionResult<IEnumerable<EmploymentTypeDocumentMappingDto>>>
            GetMappingsByEmploymentType(int employmentTypeId)
        {
            var mappingList = await _context.EmploymentTypeDocumentMappings
                .AsNoTracking()
                .Where(m =>
                    m.EmploymentTypeId == employmentTypeId &&
                    m.IsActive)
                .Select(m => new EmploymentTypeDocumentMappingDto
                {
                    EmploymentTypeDocumentMappingId =
                        m.EmploymentTypeDocumentMappingId,

                    EmploymentTypeId =
                        m.EmploymentTypeId,

                    DocumentTypeId =
                        m.DocumentTypeId,

                    IsMandatory =
                        m.IsMandatory,

                    IsActive =
                        m.IsActive,

                    CreatedBy =
                        m.CreatedBy,

                    CreatedAt =
                        m.CreatedAt,

                    ModifiedBy =
                        m.ModifiedBy,

                    ModifiedAt =
                        m.ModifiedAt
                })
                .ToListAsync();

            var documentTypeIds = mappingList
                .Select(m => m.DocumentTypeId)
                .Distinct()
                .ToList();

            var documentTypes = await _context.DocumentTypeMasters
                .AsNoTracking()
                .Where(d =>
                    documentTypeIds.Contains(d.DocumentTypeId) &&
                    d.IsActive)
                .ToDictionaryAsync(
                    d => d.DocumentTypeId,
                    d => d.DocumentTypeName);

            mappingList = mappingList
                .Where(m =>
                    documentTypes.ContainsKey(m.DocumentTypeId))
                .ToList();

            foreach (var mapping in mappingList)
            {
                mapping.DocumentTypeName =
                    documentTypes[mapping.DocumentTypeId];
            }

            return Ok(mappingList);
        }

        // POST: api/EmploymentTypeDocumentMapping
        [HttpPost]
        public async Task<ActionResult<EmploymentTypeDocumentMappingDto>>
            CreateMapping(
                [FromBody] EmploymentTypeDocumentMappingDto mappingDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // ---------------------------------------------------------
            // 1. Check Employment Type exists
            // ---------------------------------------------------------
            var employmentTypeExists = await _context.EmploymentTypes
                .AsNoTracking()
                .AnyAsync(e =>
                    e.EmploymentTypeId == mappingDto.EmploymentTypeId);

            if (!employmentTypeExists)
            {
                return BadRequest(new
                {
                    Message =
                        $"EmploymentTypeId {mappingDto.EmploymentTypeId} does not exist."
                });
            }

            // ---------------------------------------------------------
            // 2. Check Document Type exists
            // ---------------------------------------------------------
            var documentTypeExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(d =>
                    d.DocumentTypeId == mappingDto.DocumentTypeId);

            if (!documentTypeExists)
            {
                return BadRequest(new
                {
                    Message =
                        $"DocumentTypeId {mappingDto.DocumentTypeId} does not exist."
                });
            }

            // ---------------------------------------------------------
            // 3. Find existing mapping
            //
            // IMPORTANT:
            // We check BOTH active and inactive records.
            // If an inactive record exists, we REACTIVATE it.
            // We do NOT create a duplicate row.
            // ---------------------------------------------------------
            var existingMapping =
                await _context.EmploymentTypeDocumentMappings
                    .FirstOrDefaultAsync(m =>
                        m.EmploymentTypeId ==
                            mappingDto.EmploymentTypeId
                        &&
                        m.DocumentTypeId ==
                            mappingDto.DocumentTypeId);

            // ---------------------------------------------------------
            // 4. Existing mapping found
            // ---------------------------------------------------------
            if (existingMapping != null)
            {
                // -----------------------------------------------------
                // Existing mapping is ACTIVE
                // -----------------------------------------------------
                if (existingMapping.IsActive)
                {
                    return Conflict(new
                    {
                        Message =
                            "This EmploymentType/DocumentType mapping already exists."
                    });
                }

                // -----------------------------------------------------
                // Existing mapping is INACTIVE
                //
                // Reactivate the same database row.
                // -----------------------------------------------------
                existingMapping.IsActive = true;
                existingMapping.IsMandatory = mappingDto.IsMandatory;
                existingMapping.ModifiedBy = mappingDto.ModifiedBy;
                existingMapping.ModifiedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                // Return the updated existing record
                var reactivatedDto =
                    new EmploymentTypeDocumentMappingDto
                    {
                        EmploymentTypeDocumentMappingId =
                            existingMapping.EmploymentTypeDocumentMappingId,

                        EmploymentTypeId =
                            existingMapping.EmploymentTypeId,

                        DocumentTypeId =
                            existingMapping.DocumentTypeId,

                        IsMandatory =
                            existingMapping.IsMandatory,

                        IsActive =
                            existingMapping.IsActive,

                        CreatedBy =
                            existingMapping.CreatedBy,

                        CreatedAt =
                            existingMapping.CreatedAt,

                        ModifiedBy =
                            existingMapping.ModifiedBy,

                        ModifiedAt =
                            existingMapping.ModifiedAt
                    };

                return Ok(reactivatedDto);
            }

            // ---------------------------------------------------------
            // 5. No existing mapping found
            //
            // Create a completely new mapping.
            // ---------------------------------------------------------
            var newMapping = new EmploymentTypeDocumentMapping
            {
                EmploymentTypeId =
                    mappingDto.EmploymentTypeId,

                DocumentTypeId =
                    mappingDto.DocumentTypeId,

                IsMandatory =
                    mappingDto.IsMandatory,

                IsActive =
                    mappingDto.IsActive,

                CreatedBy =
                    mappingDto.CreatedBy,

                CreatedAt =
                    DateTime.Now,

                ModifiedBy =
                    null,

                ModifiedAt =
                    null
            };

            _context.EmploymentTypeDocumentMappings.Add(newMapping);

            await _context.SaveChangesAsync();

            mappingDto.EmploymentTypeDocumentMappingId =
                newMapping.EmploymentTypeDocumentMappingId;

            mappingDto.CreatedAt =
                newMapping.CreatedAt;

            return CreatedAtAction(
                nameof(GetMappingById),
                new
                {
                    id = newMapping.EmploymentTypeDocumentMappingId
                },
                mappingDto);
        }

        // PUT: api/EmploymentTypeDocumentMapping/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMapping(
            int id,
            [FromBody] EmploymentTypeDocumentMappingDto mappingDto)
        {
            if (id != mappingDto.EmploymentTypeDocumentMappingId)
            {
                return BadRequest(new
                {
                    Message =
                        "EmploymentTypeDocumentMappingId in the URL does not match the payload."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingMapping =
                await _context.EmploymentTypeDocumentMappings
                    .FirstOrDefaultAsync(
                        m =>
                            m.EmploymentTypeDocumentMappingId == id);

            if (existingMapping == null)
            {
                return NotFound(new
                {
                    Message =
                        $"Mapping with Id {id} not found."
                });
            }

            var employmentTypeExists =
                await _context.EmploymentTypes
                    .AsNoTracking()
                    .AnyAsync(
                        e =>
                            e.EmploymentTypeId ==
                            mappingDto.EmploymentTypeId);

            if (!employmentTypeExists)
            {
                return BadRequest(new
                {
                    Message =
                        $"EmploymentTypeId {mappingDto.EmploymentTypeId} does not exist."
                });
            }

            var documentTypeExists =
                await _context.DocumentTypeMasters
                    .AsNoTracking()
                    .AnyAsync(
                        d =>
                            d.DocumentTypeId ==
                            mappingDto.DocumentTypeId);

            if (!documentTypeExists)
            {
                return BadRequest(new
                {
                    Message =
                        $"DocumentTypeId {mappingDto.DocumentTypeId} does not exist."
                });
            }

            // Check duplicate mapping against another record
            var isDuplicateMapping =
                await _context.EmploymentTypeDocumentMappings
                    .AsNoTracking()
                    .AnyAsync(
                        m =>
                            m.EmploymentTypeId ==
                                mappingDto.EmploymentTypeId
                            &&
                            m.DocumentTypeId ==
                                mappingDto.DocumentTypeId
                            &&
                            m.EmploymentTypeDocumentMappingId != id);

            if (isDuplicateMapping)
            {
                return Conflict(new
                {
                    Message =
                        "This EmploymentType/DocumentType mapping already exists."
                });
            }

            existingMapping.EmploymentTypeId =
                mappingDto.EmploymentTypeId;

            existingMapping.DocumentTypeId =
                mappingDto.DocumentTypeId;

            existingMapping.IsMandatory =
                mappingDto.IsMandatory;

            existingMapping.IsActive =
                mappingDto.IsActive;

            existingMapping.ModifiedBy =
                mappingDto.ModifiedBy;

            existingMapping.ModifiedAt =
                DateTime.Now;

            // CreatedBy / CreatedAt intentionally
            // not overwritten on update.

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/EmploymentTypeDocumentMapping/5
        // Hard delete
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMapping(int id)
        {
            var mapping =
                await _context.EmploymentTypeDocumentMappings
                    .FirstOrDefaultAsync(
                        m =>
                            m.EmploymentTypeDocumentMappingId == id);

            if (mapping == null)
            {
                return NotFound(new
                {
                    Message =
                        $"Mapping with Id {id} not found."
                });
            }

            _context.EmploymentTypeDocumentMappings.Remove(mapping);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}