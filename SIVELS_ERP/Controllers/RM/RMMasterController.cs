using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.RM;
using SIVELS_ERP.DTOs.RM;

namespace SIVELS_ERP.Controllers.RM
{
    [ApiController]
    [Route("api/[controller]")]
    public class RMMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<RMMasterController> _logger;

        private static readonly string[] AllowedDocumentExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png" };
        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

        public RMMasterController(ApplicationDbContext context, IWebHostEnvironment environment, ILogger<RMMasterController> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        // GET: api/RMMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RMMasterDto>>> GetAll()
        {
            var list = await _context.RMMasters
                .AsNoTracking()
                .Select(r => new RMMasterDto
                {
                    RMId = r.RMId,
                    RMCode = r.RMCode,
                    FullName = r.FullName,
                    DateOfBirth = r.DateOfBirth,
                    GenderId = r.GenderId,
                    Address = r.Address,
                    StateId = r.StateId,
                    CityId = r.CityId,
                    Pincode = r.Pincode,
                    MobileNumber = r.MobileNumber,
                    EmailAddress = r.EmailAddress,
                    Branch = r.Branch,
                    DateJoined = r.DateJoined,
                    AadharDocumentPath = r.AadharDocumentPath,
                    AccountNumber = r.AccountNumber,
                    IFSCCode = r.IFSCCode,
                    ProfileImagePath = r.ProfileImagePath,
                    IsActive = r.IsActive,
                    CreatedBy = r.CreatedBy,
                    CreatedAt = r.CreatedAt,
                    ModifiedBy = r.ModifiedBy,
                    ModifiedAt = r.ModifiedAt
                })
                .ToListAsync();

            await AttachLookupNamesAsync(list);

            return Ok(list);
        }

        // GET: api/RMMaster/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<RMMasterDto>> GetById(long id)
        {
            var entity = await _context.RMMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RMId == id);

            if (entity == null)
            {
                return NotFound(new { Message = $"RM with Id {id} not found." });
            }

            var dto = new RMMasterDto
            {
                RMId = entity.RMId,
                RMCode = entity.RMCode,
                FullName = entity.FullName,
                DateOfBirth = entity.DateOfBirth,
                GenderId = entity.GenderId,
                Address = entity.Address,
                StateId = entity.StateId,
                CityId = entity.CityId,
                Pincode = entity.Pincode,
                MobileNumber = entity.MobileNumber,
                EmailAddress = entity.EmailAddress,
                Branch = entity.Branch,
                DateJoined = entity.DateJoined,
                AadharDocumentPath = entity.AadharDocumentPath,
                AccountNumber = entity.AccountNumber,
                IFSCCode = entity.IFSCCode,
                ProfileImagePath = entity.ProfileImagePath,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };

            var list = new List<RMMasterDto> { dto };
            await AttachLookupNamesAsync(list);

            return Ok(dto);
        }

        // POST: api/RMMaster
        [HttpPost]
        public async Task<ActionResult<RMMasterDto>> Create([FromBody] RMMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (lookupsValid, lookupError) = await ValidateLookupsAsync(dto);
            if (!lookupsValid)
            {
                return BadRequest(new { Message = lookupError });
            }

            var generatedRMCode = await GenerateNextRMCodeAsync();

            var newEntity = new RMMaster
            {
                RMCode = generatedRMCode,
                FullName = dto.FullName.Trim(),
                DateOfBirth = dto.DateOfBirth,
                GenderId = dto.GenderId,
                Address = dto.Address?.Trim(),
                StateId = dto.StateId,
                CityId = dto.CityId,
                Pincode = dto.Pincode?.Trim(),
                MobileNumber = dto.MobileNumber.Trim(),
                EmailAddress = dto.EmailAddress?.Trim(),
                Branch = dto.Branch?.Trim(),
                DateJoined = dto.DateJoined,
                AccountNumber = dto.AccountNumber?.Trim(),
                IFSCCode = dto.IFSCCode?.Trim().ToUpperInvariant(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
                // AadharDocumentPath / ProfileImagePath intentionally NOT set here — use upload endpoints after create
            };

            _context.RMMasters.Add(newEntity);
            await _context.SaveChangesAsync();

            dto.RMId = newEntity.RMId;
            dto.RMCode = newEntity.RMCode;
            dto.CreatedAt = newEntity.CreatedAt;

            return CreatedAtAction(nameof(GetById), new { id = newEntity.RMId }, dto);
        }

        // PUT: api/RMMaster/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] RMMasterDto dto)
        {
            if (id != dto.RMId)
            {
                return BadRequest(new { Message = "RMId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEntity = await _context.RMMasters.FirstOrDefaultAsync(r => r.RMId == id);

            if (existingEntity == null)
            {
                return NotFound(new { Message = $"RM with Id {id} not found." });
            }

            var (lookupsValid, lookupError) = await ValidateLookupsAsync(dto);
            if (!lookupsValid)
            {
                return BadRequest(new { Message = lookupError });
            }

            // RMId, RMCode, CreatedBy, CreatedAt are intentionally never changed on update
            existingEntity.FullName = dto.FullName.Trim();
            existingEntity.DateOfBirth = dto.DateOfBirth;
            existingEntity.GenderId = dto.GenderId;
            existingEntity.Address = dto.Address?.Trim();
            existingEntity.StateId = dto.StateId;
            existingEntity.CityId = dto.CityId;
            existingEntity.Pincode = dto.Pincode?.Trim();
            existingEntity.MobileNumber = dto.MobileNumber.Trim();
            existingEntity.EmailAddress = dto.EmailAddress?.Trim();
            existingEntity.Branch = dto.Branch?.Trim();
            existingEntity.DateJoined = dto.DateJoined;
            existingEntity.AccountNumber = dto.AccountNumber?.Trim();
            existingEntity.IFSCCode = dto.IFSCCode?.Trim().ToUpperInvariant();
            existingEntity.IsActive = dto.IsActive;
            existingEntity.ModifiedBy = dto.ModifiedBy;
            existingEntity.ModifiedAt = DateTime.UtcNow;
            // AadharDocumentPath / ProfileImagePath intentionally not touched here — use upload endpoints to replace

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/RMMaster/5 (hard delete)
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var entity = await _context.RMMasters.FirstOrDefaultAsync(r => r.RMId == id);

            if (entity == null)
            {
                return NotFound(new { Message = $"RM with Id {id} not found." });
            }

            _context.RMMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/RMMaster/upload-aadhar/5
        [HttpPost("upload-aadhar/{id:long}")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<ActionResult> UploadAadhar(long id, [FromForm] IFormFile file)
        {
            var rm = await _context.RMMasters.FirstOrDefaultAsync(r => r.RMId == id);
            if (rm == null)
            {
                return NotFound(new { Message = $"RM with Id {id} not found." });
            }

            var savedPath = await SaveFileAsync(file, "RMAadhar", AllowedDocumentExtensions);
            if (savedPath == null)
            {
                return BadRequest(new { Message = "Invalid file. Allowed types: pdf, jpg, jpeg, png. Max size 10 MB." });
            }

            rm.AadharDocumentPath = savedPath;
            rm.ModifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new { AadharDocumentPath = savedPath });
        }

        // POST: api/RMMaster/upload-profile-image/5
        [HttpPost("upload-profile-image/{id:long}")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<ActionResult> UploadProfileImage(long id, [FromForm] IFormFile file)
        {
            var rm = await _context.RMMasters.FirstOrDefaultAsync(r => r.RMId == id);
            if (rm == null)
            {
                return NotFound(new { Message = $"RM with Id {id} not found." });
            }

            var savedPath = await SaveFileAsync(file, "RMProfileImages", AllowedImageExtensions);
            if (savedPath == null)
            {
                return BadRequest(new { Message = "Invalid file. Allowed types: jpg, jpeg, png. Max size 10 MB." });
            }

            rm.ProfileImagePath = savedPath;
            rm.ModifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new { ProfileImagePath = savedPath });
        }

        // GET: api/RMMaster/download?path=RMAadhar/xxx.pdf
        [HttpGet("download")]
        public IActionResult Download([FromQuery] string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return BadRequest(new { Message = "path is required." });
            }

            var fullPath = Path.Combine(_environment.ContentRootPath, "UploadedFiles", path);

            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound(new { Message = "File not found on server." });
            }

            var bytes = System.IO.File.ReadAllBytes(fullPath);
            return File(bytes, "application/octet-stream", Path.GetFileName(fullPath));
        }

        private async Task<string?> SaveFileAsync(IFormFile file, string subFolder, string[] allowedExtensions)
        {
            if (file == null || file.Length == 0 || file.Length > MaxFileSizeBytes)
            {
                return null;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                return null;
            }

            var uploadRoot = Path.Combine(_environment.ContentRootPath, "UploadedFiles", subFolder);
            Directory.CreateDirectory(uploadRoot);

            var safeFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadRoot, safeFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine(subFolder, safeFileName).Replace("\\", "/");
        }

        // Generates the next RM code in the format RM0001, RM0002, ...
        private async Task<string> GenerateNextRMCodeAsync()
        {
            const string prefix = "RM";
            const int padLength = 4;

            var lastCode = await _context.RMMasters
                .AsNoTracking()
                .OrderByDescending(r => r.RMId)
                .Select(r => r.RMCode)
                .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastCode) && lastCode.StartsWith(prefix))
            {
                var numericPart = lastCode.Substring(prefix.Length);
                if (int.TryParse(numericPart, out var parsedNumber))
                {
                    nextNumber = parsedNumber + 1;
                }
            }

            return $"{prefix}{nextNumber.ToString().PadLeft(padLength, '0')}";
        }

        // Validates GenderId / StateId / CityId FK references before insert/update.
        // Returns a tuple instead of using an out parameter, since async methods can't have ref/in/out params (CS1988).
        private async Task<(bool IsValid, string? Error)> ValidateLookupsAsync(RMMasterDto dto)
        {
            if (dto.GenderId.HasValue)
            {
                var exists = await _context.GenderMasters.AsNoTracking().AnyAsync(g => g.GenderId == dto.GenderId.Value);
                if (!exists)
                {
                    return (false, $"GenderId {dto.GenderId} does not exist.");
                }
            }

            if (dto.StateId.HasValue)
            {
                var exists = await _context.States.AsNoTracking().AnyAsync(s => s.StateId == dto.StateId.Value);
                if (!exists)
                {
                    return (false, $"StateId {dto.StateId} does not exist.");
                }
            }

            if (dto.CityId.HasValue)
            {
                var exists = await _context.Cities.AsNoTracking().AnyAsync(c => c.CityId == dto.CityId.Value);
                if (!exists)
                {
                    return (false, $"CityId {dto.CityId} does not exist.");
                }
            }

            return (true, null);
        }

        // Attaches GenderName / StateName / CityName for display, same pattern as before
        private async Task AttachLookupNamesAsync(List<RMMasterDto> list)
        {
            var genderIds = list.Where(x => x.GenderId.HasValue).Select(x => x.GenderId!.Value).Distinct().ToList();
            var stateIds = list.Where(x => x.StateId.HasValue).Select(x => x.StateId!.Value).Distinct().ToList();
            var cityIds = list.Where(x => x.CityId.HasValue).Select(x => x.CityId!.Value).Distinct().ToList();

            var genders = genderIds.Count == 0
                ? new Dictionary<int, string?>()
                : await _context.GenderMasters.AsNoTracking()
                    .Where(g => genderIds.Contains(g.GenderId))
                    .ToDictionaryAsync(g => g.GenderId, g => (string?)g.GenderName);

            var states = stateIds.Count == 0
                ? new Dictionary<int, string?>()
                : await _context.States.AsNoTracking()
                    .Where(s => stateIds.Contains(s.StateId))
                    .ToDictionaryAsync(s => s.StateId, s => (string?)s.StateName);

            var cities = cityIds.Count == 0
                ? new Dictionary<int, string?>()
                : await _context.Cities.AsNoTracking()
                    .Where(c => cityIds.Contains(c.CityId))
                    .ToDictionaryAsync(c => c.CityId, c => (string?)c.CityName);

            foreach (var item in list)
            {
                item.GenderName = item.GenderId.HasValue && genders.TryGetValue(item.GenderId.Value, out var g) ? g : null;
                item.StateName = item.StateId.HasValue && states.TryGetValue(item.StateId.Value, out var s) ? s : null;
                item.CityName = item.CityId.HasValue && cities.TryGetValue(item.CityId.Value, out var c) ? c : null;
            }
        }
    }
}