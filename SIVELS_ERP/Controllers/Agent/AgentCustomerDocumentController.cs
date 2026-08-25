using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Agent;
using SIVELS_ERP.Models.Agent.Dtos;


namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentCustomerDocumentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<AgentCustomerDocumentController> _logger;

        private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

        public AgentCustomerDocumentController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            ILogger<AgentCustomerDocumentController> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        // GET: api/AgentCustomerDocument
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AgentCustomerDocumentDto>>> GetAllDocuments()
        {
            var documentList = await _context.AgentCustomerDocuments
                .AsNoTracking()
                .Select(d => new AgentCustomerDocumentDto
                {
                    AgentCustomerDocumentId = d.AgentCustomerDocumentId,
                    AgentCustomerId = d.AgentCustomerId,
                    DocumentTypeId = d.DocumentTypeId,
                    FileName = d.FileName,
                    FilePath = d.FilePath,
                    IsActive = d.IsActive,
                    CreatedBy = d.CreatedBy,
                    CreatedAt = d.CreatedAt,
                    ModifiedBy = d.ModifiedBy,
                    ModifiedAt = d.ModifiedAt
                })
                .ToListAsync();

            var documentTypeIds = documentList.Select(d => d.DocumentTypeId).Distinct().ToList();
            var documentTypes = await _context.DocumentTypeMasters
                .AsNoTracking()
                .Where(dt => documentTypeIds.Contains(dt.DocumentTypeId))
                .ToDictionaryAsync(dt => (long)dt.DocumentTypeId, dt => dt.DocumentTypeName);

            foreach (var doc in documentList)
            {
                doc.DocumentTypeName = documentTypes.TryGetValue(doc.DocumentTypeId, out var name) ? name : null;
            }

            return Ok(documentList);
        }

        // GET: api/AgentCustomerDocument/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<AgentCustomerDocumentDto>> GetDocumentById(long id)
        {
            var document = await _context.AgentCustomerDocuments
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.AgentCustomerDocumentId == id);

            if (document == null)
            {
                return NotFound(new { Message = $"Document with Id {id} not found." });
            }

            var documentType = await _context.DocumentTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(dt => dt.DocumentTypeId == document.DocumentTypeId);

            var documentDto = new AgentCustomerDocumentDto
            {
                AgentCustomerDocumentId = document.AgentCustomerDocumentId,
                AgentCustomerId = document.AgentCustomerId,
                DocumentTypeId = document.DocumentTypeId,
                FileName = document.FileName,
                FilePath = document.FilePath,
                IsActive = document.IsActive,
                CreatedBy = document.CreatedBy,
                CreatedAt = document.CreatedAt,
                ModifiedBy = document.ModifiedBy,
                ModifiedAt = document.ModifiedAt,
                DocumentTypeName = documentType?.DocumentTypeName
            };

            return Ok(documentDto);
        }

        // GET: api/AgentCustomerDocument/bycustomer/5
        [HttpGet("bycustomer/{agentCustomerId:long}")]
        public async Task<ActionResult<IEnumerable<AgentCustomerDocumentDto>>> GetDocumentsByCustomer(long agentCustomerId)
        {
            var documentList = await _context.AgentCustomerDocuments
                .AsNoTracking()
                .Where(d => d.AgentCustomerId == agentCustomerId)
                .Select(d => new AgentCustomerDocumentDto
                {
                    AgentCustomerDocumentId = d.AgentCustomerDocumentId,
                    AgentCustomerId = d.AgentCustomerId,
                    DocumentTypeId = d.DocumentTypeId,
                    FileName = d.FileName,
                    FilePath = d.FilePath,
                    IsActive = d.IsActive,
                    CreatedBy = d.CreatedBy,
                    CreatedAt = d.CreatedAt,
                    ModifiedBy = d.ModifiedBy,
                    ModifiedAt = d.ModifiedAt
                })
                .ToListAsync();

            var documentTypeIds = documentList.Select(d => d.DocumentTypeId).Distinct().ToList();
            var documentTypes = await _context.DocumentTypeMasters
                .AsNoTracking()
                .Where(dt => documentTypeIds.Contains(dt.DocumentTypeId))
                .ToDictionaryAsync(dt => (long)dt.DocumentTypeId, dt => dt.DocumentTypeName);

            foreach (var doc in documentList)
            {
                doc.DocumentTypeName = documentTypes.TryGetValue(doc.DocumentTypeId, out var name) ? name : null;
            }

            return Ok(documentList);
        }

        // POST: api/AgentCustomerDocument/upload
        // multipart/form-data: file (the actual file), agentCustomerId, documentTypeId, createdBy
        [HttpPost("upload")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<ActionResult<AgentCustomerDocumentDto>> UploadDocument(
            [FromForm] IFormFile file,
            [FromForm] long agentCustomerId,
            [FromForm] long documentTypeId,
            [FromForm] long? createdBy)
        {
            // ---- Validation ----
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

            var customerExists = await _context.AgentAddCustomers
                .AsNoTracking()
                .AnyAsync(c => c.AgentCustomerId == agentCustomerId);

            if (!customerExists)
            {
                return BadRequest(new { Message = $"AgentCustomerId {agentCustomerId} does not exist." });
            }

            var documentTypeExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(dt => dt.DocumentTypeId == documentTypeId);

            if (!documentTypeExists)
            {
                return BadRequest(new { Message = $"DocumentTypeId {documentTypeId} does not exist." });
            }

            // ---- Save file to disk ----
            var uploadRoot = Path.Combine(_environment.ContentRootPath, "UploadedFiles", "AgentCustomers", agentCustomerId.ToString());
            Directory.CreateDirectory(uploadRoot);

            // Generate a unique, safe file name to avoid collisions/overwrites and path traversal issues
            var safeFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadRoot, safeFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Store a relative path in the DB (never the absolute server path)
            var relativePath = Path.Combine("UploadedFiles", "AgentCustomers", agentCustomerId.ToString(), safeFileName)
                .Replace("\\", "/");

            // ---- Save DB record ----
            var newDocument = new AgentCustomerDocument
            {
                AgentCustomerId = agentCustomerId,
                DocumentTypeId = documentTypeId,
                FileName = file.FileName, // original name, for display purposes
                FilePath = relativePath,  // actual stored path
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.AgentCustomerDocuments.Add(newDocument);
            await _context.SaveChangesAsync();

            var resultDto = new AgentCustomerDocumentDto
            {
                AgentCustomerDocumentId = newDocument.AgentCustomerDocumentId,
                AgentCustomerId = newDocument.AgentCustomerId,
                DocumentTypeId = newDocument.DocumentTypeId,
                FileName = newDocument.FileName,
                FilePath = newDocument.FilePath,
                IsActive = newDocument.IsActive,
                CreatedBy = newDocument.CreatedBy,
                CreatedAt = newDocument.CreatedAt
            };

            return CreatedAtAction(nameof(GetDocumentById), new { id = newDocument.AgentCustomerDocumentId }, resultDto);
        }

        // GET: api/AgentCustomerDocument/download/5
        [HttpGet("download/{id:long}")]
        public async Task<IActionResult> DownloadDocument(long id)
        {
            var document = await _context.AgentCustomerDocuments
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.AgentCustomerDocumentId == id);

            if (document == null)
            {
                return NotFound(new { Message = $"Document with Id {id} not found." });
            }

            var fullPath = Path.Combine(_environment.ContentRootPath, document.FilePath);

            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound(new { Message = "File not found on server." });
            }

            var contentType = "application/octet-stream";
            var bytes = await System.IO.File.ReadAllBytesAsync(fullPath);

            return File(bytes, contentType, document.FileName ?? Path.GetFileName(fullPath));
        }

        // PUT: api/AgentCustomerDocument/5 (metadata only — not re-uploading the file)
        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateDocument(long id, [FromBody] AgentCustomerDocumentDto documentDto)
        {
            if (id != documentDto.AgentCustomerDocumentId)
            {
                return BadRequest(new { Message = "AgentCustomerDocumentId in the URL does not match the payload." });
            }

            var existingDocument = await _context.AgentCustomerDocuments.FirstOrDefaultAsync(d => d.AgentCustomerDocumentId == id);

            if (existingDocument == null)
            {
                return NotFound(new { Message = $"Document with Id {id} not found." });
            }

            var documentTypeExists = await _context.DocumentTypeMasters
                .AsNoTracking()
                .AnyAsync(dt => dt.DocumentTypeId == documentDto.DocumentTypeId);

            if (!documentTypeExists)
            {
                return BadRequest(new { Message = $"DocumentTypeId {documentDto.DocumentTypeId} does not exist." });
            }

            existingDocument.DocumentTypeId = documentDto.DocumentTypeId;
            existingDocument.IsActive = documentDto.IsActive;
            existingDocument.ModifiedBy = documentDto.ModifiedBy;
            existingDocument.ModifiedAt = DateTime.UtcNow;
            // FilePath / FileName intentionally not changed here — use /upload again to replace the file

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/AgentCustomerDocument/5 (removes DB record AND the physical file)
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteDocument(long id)
        {
            var document = await _context.AgentCustomerDocuments.FirstOrDefaultAsync(d => d.AgentCustomerDocumentId == id);

            if (document == null)
            {
                return NotFound(new { Message = $"Document with Id {id} not found." });
            }

            var fullPath = Path.Combine(_environment.ContentRootPath, document.FilePath);
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            _context.AgentCustomerDocuments.Remove(document);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}