using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Agent;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentTypeMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DocumentTypeMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // GET ALL
        // GET: api/DocumentTypeMaster
        // ============================================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocumentTypeMasterDto>>> GetAll()
        {
            var documentTypes = await _context.DocumentTypeMasters
                .AsNoTracking()
                .OrderBy(d => d.DocumentTypeName)
                .Select(d => new DocumentTypeMasterDto
                {
                    DocumentTypeId = d.DocumentTypeId,
                    DocumentTypeCode = d.DocumentTypeCode,
                    DocumentTypeName = d.DocumentTypeName,
                    IsActive = d.IsActive,
                    CreatedBy = d.CreatedBy,
                    CreatedAt = d.CreatedAt,
                    ModifiedBy = d.ModifiedBy,
                    ModifiedAt = d.ModifiedAt
                })
                .ToListAsync();

            var documentTypeIds = documentTypes
                .Select(d => d.DocumentTypeId)
                .ToList();

            var mappings = await _context.EmploymentTypeDocumentMappings
                .AsNoTracking()
                .Where(m =>
                    documentTypeIds.Contains(m.DocumentTypeId) &&
                    m.IsActive)
                .Select(m => new
                {
                    m.DocumentTypeId,
                    m.EmploymentTypeId
                })
                .ToListAsync();

            var employmentTypeIds = mappings
                .Select(m => m.EmploymentTypeId)
                .Distinct()
                .ToList();

            var employmentTypes = await _context.EmploymentTypes
                .AsNoTracking()
                .Where(e =>
                    employmentTypeIds.Contains(e.EmploymentTypeId))
                .ToDictionaryAsync(
                    e => e.EmploymentTypeId,
                    e => e.EmploymentTypeName
                );

            foreach (var documentType in documentTypes)
            {
                var documentMappings = mappings
                    .Where(m =>
                        m.DocumentTypeId == documentType.DocumentTypeId)
                    .ToList();

                var employmentNames = documentMappings
                    .Select(m =>
                        employmentTypes.TryGetValue(
                            m.EmploymentTypeId,
                            out var name)
                            ? name
                            : null)
                    .Where(name =>
                        !string.IsNullOrWhiteSpace(name))
                    .Distinct()
                    .ToList();

                documentType.EmploymentTypeName =
                    employmentNames.Any()
                        ? string.Join(", ", employmentNames)
                        : "Not Mapped";

                documentType.EmploymentTypeId =
                    documentMappings
                        .Select(m => (int?)m.EmploymentTypeId)
                        .FirstOrDefault();
            }

            return Ok(documentTypes);
        }

        // ============================================================
        // GET BY ID
        // GET: api/DocumentTypeMaster/5
        // ============================================================
        [HttpGet("{id:long}")]
        public async Task<ActionResult<DocumentTypeMasterDto>> GetById(long id)
        {
            var documentType = await _context.DocumentTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(d =>
                    d.DocumentTypeId == id);

            if (documentType == null)
            {
                return NotFound(new
                {
                    message = $"Document type with Id {id} not found."
                });
            }

            var mappings = await _context.EmploymentTypeDocumentMappings
                .AsNoTracking()
                .Where(m =>
                    m.DocumentTypeId == id &&
                    m.IsActive)
                .Select(m => m.EmploymentTypeId)
                .ToListAsync();

            var employmentTypeIds = mappings
                .Distinct()
                .ToList();

            var employmentTypes = await _context.EmploymentTypes
                .AsNoTracking()
                .Where(e =>
                    employmentTypeIds.Contains(e.EmploymentTypeId))
                .ToDictionaryAsync(
                    e => e.EmploymentTypeId,
                    e => e.EmploymentTypeName
                );

            var employmentNames = mappings
                .Select(idValue =>
                    employmentTypes.TryGetValue(
                        idValue,
                        out var name)
                        ? name
                        : null)
                .Where(name =>
                    !string.IsNullOrWhiteSpace(name))
                .Distinct()
                .ToList();

            var response = new DocumentTypeMasterDto
            {
                DocumentTypeId = documentType.DocumentTypeId,
                DocumentTypeCode = documentType.DocumentTypeCode,
                DocumentTypeName = documentType.DocumentTypeName,

                EmploymentTypeId = mappings
                    .Select(x => (int?)x)
                    .FirstOrDefault(),

                EmploymentTypeName =
                    employmentNames.Any()
                        ? string.Join(", ", employmentNames)
                        : "Not Mapped",

                IsActive = documentType.IsActive,
                CreatedBy = documentType.CreatedBy,
                CreatedAt = documentType.CreatedAt,
                ModifiedBy = documentType.ModifiedBy,
                ModifiedAt = documentType.ModifiedAt
            };

            return Ok(response);
        }

        // ============================================================
        // CREATE
        // POST: api/DocumentTypeMaster
        // ============================================================
        [HttpPost]
        public async Task<ActionResult<DocumentTypeMasterDto>> Create(
            [FromBody] DocumentTypeMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(dto.DocumentTypeCode))
            {
                return BadRequest(new
                {
                    message = "Document type code is required."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.DocumentTypeName))
            {
                return BadRequest(new
                {
                    message = "Document type name is required."
                });
            }

            if (!dto.EmploymentTypeId.HasValue ||
                dto.EmploymentTypeId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "Employment type is required."
                });
            }

            var employmentType =
                await _context.EmploymentTypes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                        e.EmploymentTypeId ==
                        dto.EmploymentTypeId.Value);

            if (employmentType == null)
            {
                return BadRequest(new
                {
                    message =
                        $"EmploymentTypeId {dto.EmploymentTypeId.Value} does not exist."
                });
            }

            var code = dto.DocumentTypeCode.Trim();

            var duplicateCodeExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(d => d.DocumentTypeCode.ToLower() == code.ToLower());

            if (duplicateCodeExists)
            {
                return Conflict(new { message = $"Document type code '{code}' already exists." });
            }

            var duplicateNameExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(d => d.DocumentTypeName.ToLower() == dto.DocumentTypeName.Trim().ToLower());

            if (duplicateNameExists)
            {
                return Conflict(new { message = $"Document type name '{dto.DocumentTypeName.Trim()}' already exists." });
            }

            if (dto.CreatedBy > int.MaxValue ||
                dto.CreatedBy < int.MinValue)
            {
                return BadRequest(new
                {
                    message = "CreatedBy value is outside the valid range."
                });
            }

            var newDocumentType = new DocumentTypeMaster
            {
                DocumentTypeCode = code,
                DocumentTypeName = dto.DocumentTypeName.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = checked((int)dto.CreatedBy),
                CreatedAt = DateTime.Now,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.DocumentTypeMasters.Add(newDocumentType);
            await _context.SaveChangesAsync();

            // ============================================================
            // REMOVE DUPLICATE MAPPING CHECK - ALLOW DUPLICATE MAPPINGS
            // ============================================================
            var newMapping = new EmploymentTypeDocumentMapping
            {
                EmploymentTypeId = dto.EmploymentTypeId.Value,
                DocumentTypeId = checked((int)newDocumentType.DocumentTypeId),
                IsMandatory = false,
                IsActive = true,
                CreatedBy = checked((int)dto.CreatedBy),
                CreatedAt = DateTime.Now,
                ModifiedBy = null,
                ModifiedAt = null
            };

            try
            {
                _context.EmploymentTypeDocumentMappings.Add(newMapping);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // If database constraint violation occurs, still allow it or handle gracefully
                // Remove the mapping and continue if needed, or log and re-throw
                _context.EmploymentTypeDocumentMappings.Remove(newMapping);
                await _context.SaveChangesAsync();
            }

            return CreatedAtAction(nameof(GetById),
                new { id = newDocumentType.DocumentTypeId },
                new DocumentTypeMasterDto
                {
                    DocumentTypeId = newDocumentType.DocumentTypeId,
                    DocumentTypeCode = newDocumentType.DocumentTypeCode,
                    DocumentTypeName = newDocumentType.DocumentTypeName,
                    EmploymentTypeId = dto.EmploymentTypeId,
                    EmploymentTypeName = employmentType.EmploymentTypeName,
                    IsActive = newDocumentType.IsActive,
                    CreatedBy = newDocumentType.CreatedBy,
                    CreatedAt = newDocumentType.CreatedAt,
                    ModifiedBy = newDocumentType.ModifiedBy,
                    ModifiedAt = newDocumentType.ModifiedAt
                });
        }

        // ============================================================
        // UPDATE
        // PUT: api/DocumentTypeMaster/5
        // ============================================================
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] DocumentTypeMasterDto dto)
        {
            if (id != dto.DocumentTypeId)
            {
                return BadRequest(new
                {
                    message =
                        "Id in URL does not match Id in request body."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(dto.DocumentTypeCode))
            {
                return BadRequest(new
                {
                    message = "Document type code is required."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.DocumentTypeName))
            {
                return BadRequest(new
                {
                    message = "Document type name is required."
                });
            }

            if (!dto.EmploymentTypeId.HasValue ||
                dto.EmploymentTypeId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "Employment type is required."
                });
            }

            var entity = await _context.DocumentTypeMasters
                .FirstOrDefaultAsync(d =>
                    d.DocumentTypeId == id);

            if (entity == null)
            {
                return NotFound(new
                {
                    message =
                        $"Document type with Id {id} not found."
                });
            }

            var employmentType =
                await _context.EmploymentTypes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e =>
                        e.EmploymentTypeId ==
                        dto.EmploymentTypeId.Value);

            if (employmentType == null)
            {
                return BadRequest(new
                {
                    message =
                        $"EmploymentTypeId {dto.EmploymentTypeId.Value} does not exist."
                });
            }

            var code = dto.DocumentTypeCode.Trim();

            var duplicateCodeExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(d => d.DocumentTypeCode.ToLower() == code.ToLower() && d.DocumentTypeId != id);

            if (duplicateCodeExists)
            {
                return Conflict(new { message = $"Document type code '{code}' already exists." });
            }

            var duplicateNameExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(d => d.DocumentTypeName.ToLower() == dto.DocumentTypeName.Trim().ToLower() && d.DocumentTypeId != id);

            if (duplicateNameExists)
            {
                return Conflict(new { message = $"Document type name '{dto.DocumentTypeName.Trim()}' already exists." });
            }

            entity.DocumentTypeCode = code;
            entity.DocumentTypeName =
                dto.DocumentTypeName.Trim();

            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedAt = DateTime.Now;

            if (dto.ModifiedBy.HasValue &&
                (dto.ModifiedBy.Value > int.MaxValue ||
                 dto.ModifiedBy.Value < int.MinValue))
            {
                return BadRequest(new
                {
                    message = "ModifiedBy value is outside the valid range."
                });
            }

            var mappings =
                await _context.EmploymentTypeDocumentMappings
                    .Where(m =>
                        m.DocumentTypeId == id)
                    .ToListAsync();

            var selectedMapping =
                mappings.FirstOrDefault(m =>
                    m.EmploymentTypeId ==
                    dto.EmploymentTypeId.Value);

            if (selectedMapping != null)
            {
                selectedMapping.IsActive = true;
                selectedMapping.ModifiedBy = dto.ModifiedBy.HasValue ? checked((int)dto.ModifiedBy.Value) : null;
                selectedMapping.ModifiedAt = DateTime.Now;
            }
            else
            {
                if (dto.CreatedBy > int.MaxValue ||
                    dto.CreatedBy < int.MinValue)
                {
                    return BadRequest(new
                    {
                        message =
                            "CreatedBy value is outside the valid range."
                    });
                }

                var newMapping =
    new EmploymentTypeDocumentMapping
    {
        EmploymentTypeId =
            dto.EmploymentTypeId.Value,

        DocumentTypeId =
            checked((int)id),

        IsMandatory = false,

        IsActive = true,

        CreatedBy =
            checked((int)dto.CreatedBy),

        CreatedAt = DateTime.Now,

        ModifiedBy = null,

        ModifiedAt = null
    };

                _context.EmploymentTypeDocumentMappings
                    .Add(newMapping);

            }

            await _context.SaveChangesAsync();

            return Ok(new DocumentTypeMasterDto
            {
                DocumentTypeId = entity.DocumentTypeId,
                DocumentTypeCode = entity.DocumentTypeCode,
                DocumentTypeName = entity.DocumentTypeName,

                EmploymentTypeId = dto.EmploymentTypeId,

                EmploymentTypeName =
                    employmentType.EmploymentTypeName,

                IsActive = entity.IsActive,

                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,

                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            });
        }

        // ============================================================
        // DELETE
        // DELETE: api/DocumentTypeMaster/5
        // ============================================================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.DocumentTypeMasters
                .FindAsync(id);

            if (entity == null)
            {
                return NotFound(new
                {
                    message = $"Document type with Id {id} not found."
                });
            }

            try
            {
                var relatedMappings = await _context.EmploymentTypeDocumentMappings
                    .Where(m => m.DocumentTypeId == id)
                    .ToListAsync();

                if (relatedMappings.Any())
                {
                    return Conflict(new
                    {
                        message = $"Cannot delete document type '{entity.DocumentTypeName}' because it is still mapped to one or more Employment Types."
                    });
                }

                _context.DocumentTypeMasters.Remove(entity);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Document type deleted successfully."
                });
            }
            catch (DbUpdateException ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;

                return Conflict(new
                {
                    message = $"Cannot delete document type '{entity.DocumentTypeName}' because it is still referenced by other records.",
                    detail = innerMessage
                });
            }
        }
    }
}