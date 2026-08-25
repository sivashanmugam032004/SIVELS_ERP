using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.RM;
using SIVELS_ERP.DTOs.RM;

namespace SIVELS_ERP.Controllers.RM
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationKYCDocumentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ApplicationKYCDocumentsController> _logger;

        private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png", ".zip" };
        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

        public ApplicationKYCDocumentsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            ILogger<ApplicationKYCDocumentsController> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        // GET: api/ApplicationKYCDocuments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApplicationKYCDocumentsDto>>> GetAll()
        {
            var list = await _context.ApplicationKYCDocuments
                .AsNoTracking()
                .Select(d => new ApplicationKYCDocumentsDto
                {
                    ApplicationKYCDocumentId = d.ApplicationKYCDocumentId,
                    ApplicationProductDetailsId = d.ApplicationProductDetailsId,
                    AadhaarLastFourDigits = d.AadhaarLastFourDigits,
                    PANCardNo = d.PANCardNo,
                    DocumentNumber = d.DocumentNumber,
                    VerificationId = d.VerificationId,
                    DocumentTypeId = d.DocumentTypeId,
                    DocumentPath = d.DocumentPath,
                    CreatedBy = d.CreatedBy,
                    CreatedAt = d.CreatedAt,
                    ModifiedBy = d.ModifiedBy,
                    ModifiedAt = d.ModifiedAt
                })
                .ToListAsync();

            await AttachLookupNamesAsync(list);

            return Ok(list);
        }

        // GET: api/ApplicationKYCDocuments/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApplicationKYCDocumentsDto>> GetById(long id)
        {
            var entity = await _context.ApplicationKYCDocuments
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.ApplicationKYCDocumentId == id);

            if (entity == null)
            {
                return NotFound(new { Message = $"ApplicationKYCDocument with Id {id} not found." });
            }

            var dto = new ApplicationKYCDocumentsDto
            {
                ApplicationKYCDocumentId = entity.ApplicationKYCDocumentId,
                ApplicationProductDetailsId = entity.ApplicationProductDetailsId,
                AadhaarLastFourDigits = entity.AadhaarLastFourDigits,
                PANCardNo = entity.PANCardNo,
                DocumentNumber = entity.DocumentNumber,
                VerificationId = entity.VerificationId,
                DocumentTypeId = entity.DocumentTypeId,
                DocumentPath = entity.DocumentPath,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };

            var list = new List<ApplicationKYCDocumentsDto> { dto };
            await AttachLookupNamesAsync(list);

            return Ok(dto);
        }

        // GET: api/ApplicationKYCDocuments/byapplication/5
        [HttpGet("byapplication/{applicationProductDetailsId:long}")]
        public async Task<ActionResult<IEnumerable<ApplicationKYCDocumentsDto>>> GetByApplication(long applicationProductDetailsId)
        {
            var list = await _context.ApplicationKYCDocuments
                .AsNoTracking()
                .Where(d => d.ApplicationProductDetailsId == applicationProductDetailsId)
                .Select(d => new ApplicationKYCDocumentsDto
                {
                    ApplicationKYCDocumentId = d.ApplicationKYCDocumentId,
                    ApplicationProductDetailsId = d.ApplicationProductDetailsId,
                    AadhaarLastFourDigits = d.AadhaarLastFourDigits,
                    PANCardNo = d.PANCardNo,
                    DocumentNumber = d.DocumentNumber,
                    VerificationId = d.VerificationId,
                    DocumentTypeId = d.DocumentTypeId,
                    DocumentPath = d.DocumentPath,
                    CreatedBy = d.CreatedBy,
                    CreatedAt = d.CreatedAt,
                    ModifiedBy = d.ModifiedBy,
                    ModifiedAt = d.ModifiedAt
                })
                .ToListAsync();

            await AttachLookupNamesAsync(list);

            return Ok(list);
        }

        // POST: api/ApplicationKYCDocuments
        [HttpPost]
        public async Task<ActionResult<ApplicationKYCDocumentsDto>> Create([FromBody] ApplicationKYCDocumentsDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var applicationExists = await _context.ApplicationProductDetails
                .AsNoTracking()
                .AnyAsync(a => a.ApplicationProductDetailsId == dto.ApplicationProductDetailsId);

            if (!applicationExists)
            {
                return BadRequest(new { Message = $"ApplicationProductDetailsId {dto.ApplicationProductDetailsId} does not exist." });
            }

            var verificationExists = await _context.VerificationMasters
                .AsNoTracking()
                .AnyAsync(v => v.VerificationId == dto.VerificationId);

            if (!verificationExists)
            {
                return BadRequest(new { Message = $"VerificationId {dto.VerificationId} does not exist." });
            }

            var documentTypeExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(dt => dt.DocumentTypeId == dto.DocumentTypeId);

            if (!documentTypeExists)
            {
                return BadRequest(new { Message = $"DocumentTypeId {dto.DocumentTypeId} does not exist." });
            }

            long? createdBy = ResolveCurrentUserId() ?? dto.CreatedBy;

            var newEntity = new ApplicationKYCDocuments
            {
                ApplicationProductDetailsId = dto.ApplicationProductDetailsId,
                AadhaarLastFourDigits = dto.AadhaarLastFourDigits?.Trim(),
                PANCardNo = dto.PANCardNo?.Trim().ToUpperInvariant(),
                DocumentNumber = dto.DocumentNumber?.Trim(),
                VerificationId = dto.VerificationId,
                DocumentTypeId = dto.DocumentTypeId,
                DocumentPath = dto.DocumentPath?.Trim(),
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.ApplicationKYCDocuments.Add(newEntity);
            await _context.SaveChangesAsync();

            dto.ApplicationKYCDocumentId = newEntity.ApplicationKYCDocumentId;
            dto.CreatedBy = newEntity.CreatedBy;
            dto.CreatedAt = newEntity.CreatedAt;

            return CreatedAtAction(nameof(GetById), new { id = newEntity.ApplicationKYCDocumentId }, dto);
        }

        // PUT: api/ApplicationKYCDocuments/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] ApplicationKYCDocumentsDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEntity = await _context.ApplicationKYCDocuments
                .FirstOrDefaultAsync(d => d.ApplicationKYCDocumentId == id);

            if (existingEntity == null)
            {
                return NotFound(new { Message = $"ApplicationKYCDocument with Id {id} not found." });
            }

            var applicationExists = await _context.ApplicationProductDetails
                .AsNoTracking()
                .AnyAsync(a => a.ApplicationProductDetailsId == dto.ApplicationProductDetailsId);

            if (!applicationExists)
            {
                return BadRequest(new { Message = $"ApplicationProductDetailsId {dto.ApplicationProductDetailsId} does not exist." });
            }

            var verificationExists = await _context.VerificationMasters
                .AsNoTracking()
                .AnyAsync(v => v.VerificationId == dto.VerificationId);

            if (!verificationExists)
            {
                return BadRequest(new { Message = $"VerificationId {dto.VerificationId} does not exist." });
            }

            var documentTypeExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(dt => dt.DocumentTypeId == dto.DocumentTypeId);

            if (!documentTypeExists)
            {
                return BadRequest(new { Message = $"DocumentTypeId {dto.DocumentTypeId} does not exist." });
            }

            // ApplicationKYCDocumentId, CreatedBy, CreatedAt are intentionally never touched here
            existingEntity.ApplicationProductDetailsId = dto.ApplicationProductDetailsId;
            existingEntity.AadhaarLastFourDigits = dto.AadhaarLastFourDigits?.Trim();
            existingEntity.PANCardNo = dto.PANCardNo?.Trim().ToUpperInvariant();
            existingEntity.DocumentNumber = dto.DocumentNumber?.Trim();
            existingEntity.VerificationId = dto.VerificationId;
            existingEntity.DocumentTypeId = dto.DocumentTypeId;
            existingEntity.DocumentPath = dto.DocumentPath?.Trim();
            existingEntity.ModifiedBy = ResolveCurrentUserId() ?? dto.ModifiedBy;
            existingEntity.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var resultDto = new ApplicationKYCDocumentsDto
            {
                ApplicationKYCDocumentId = existingEntity.ApplicationKYCDocumentId,
                ApplicationProductDetailsId = existingEntity.ApplicationProductDetailsId,
                AadhaarLastFourDigits = existingEntity.AadhaarLastFourDigits,
                PANCardNo = existingEntity.PANCardNo,
                DocumentNumber = existingEntity.DocumentNumber,
                VerificationId = existingEntity.VerificationId,
                DocumentTypeId = existingEntity.DocumentTypeId,
                DocumentPath = existingEntity.DocumentPath,
                CreatedBy = existingEntity.CreatedBy,
                CreatedAt = existingEntity.CreatedAt,
                ModifiedBy = existingEntity.ModifiedBy,
                ModifiedAt = existingEntity.ModifiedAt
            };

            return Ok(resultDto);
        }

        // POST: api/ApplicationKYCDocuments/upload
        [HttpPost("upload")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<ActionResult> UploadDocument([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { Message = "No file was uploaded." });
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return BadRequest(new { Message = "File size exceeds the 10 MB limit." });
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return BadRequest(new { Message = $"File type '{extension}' is not allowed. Allowed types: {string.Join(", ", AllowedExtensions)}" });
            }

            var uploadRoot = Path.Combine(_environment.ContentRootPath, "UploadedFiles", "KYCDocuments");
            Directory.CreateDirectory(uploadRoot);

            var safeFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadRoot, safeFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = Path.Combine("UploadedFiles", "KYCDocuments", safeFileName)
                .Replace("\\", "/");

            return Ok(new { DocumentPath = relativePath, OriginalFileName = file.FileName });
        }

        // GET: api/ApplicationKYCDocuments/download?path=UploadedFiles/KYCDocuments/xxx.pdf
        [HttpGet("download")]
        public IActionResult DownloadDocument([FromQuery] string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return BadRequest(new { Message = "path is required." });
            }

            var fullPath = Path.Combine(_environment.ContentRootPath, path);

            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound(new { Message = "File not found on server." });
            }

            var bytes = System.IO.File.ReadAllBytes(fullPath);
            return File(bytes, "application/octet-stream", Path.GetFileName(fullPath));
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

        private async Task AttachLookupNamesAsync(List<ApplicationKYCDocumentsDto> list)
        {
            if (list.Count == 0) return;

            var verificationIds = list.Select(x => x.VerificationId).Distinct().ToList();
            var documentTypeIds = list.Select(x => x.DocumentTypeId).Distinct().ToList();

            var verifications = await _context.VerificationMasters
                .AsNoTracking()
                .Where(v => verificationIds.Contains(v.VerificationId))
                .ToDictionaryAsync(v => v.VerificationId, v => v.VerificationName);

            var documentTypes = await _context.DocumentTypeMasters
                .AsNoTracking()
                .Where(dt => documentTypeIds.Contains(dt.DocumentTypeId))
                .ToDictionaryAsync(dt => (long)dt.DocumentTypeId, dt => dt.DocumentTypeName);

            foreach (var item in list)
            {
                item.VerificationName = verifications.TryGetValue(item.VerificationId, out var vn) ? vn : null;
                item.DocumentTypeName = documentTypes.TryGetValue(item.DocumentTypeId, out var dtn) ? dtn : null;
            }
        }
    }
}