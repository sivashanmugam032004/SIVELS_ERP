using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;
using SIVELS_ERP.Models.RM;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AgentMasterController> _logger;
        private readonly IWebHostEnvironment _environment;

        // Allowed file types per document category
        private static readonly string[] AadhaarAllowedExtensions = { ".jpg", ".jpeg", ".png", ".pdf" };
        private static readonly string[] ProfileImageAllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        // AgentCode auto-generation settings (format: AG0001, AG0002, ...)
        private const string AgentCodePrefix = "AG";
        private const int AgentCodeNumberPadding = 4;
        private const int AgentCodeGenerationMaxRetries = 5;

        public AgentMasterController(ApplicationDbContext context, ILogger<AgentMasterController> logger, IWebHostEnvironment environment)
        {
            _context = context;
            _logger = logger;
            _environment = environment;
        }

        // GET: api/AgentMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AgentMasterDto>>> GetAllAgents()
        {
            var agentList = await _context.AgentMasters
                .AsNoTracking()
                .Join(_context.GenderMasters.AsNoTracking(),
                    a => a.GenderId,
                    g => g.GenderId,
                    (a, g) => new { a, g })
                .GroupJoin(_context.RMMasters.AsNoTracking(),
                    ag => ag.a.RMId,
                    r => r.RMId,
                    (ag, rMatches) => new { ag.a, ag.g, rMatches })
                .SelectMany(
                    x => x.rMatches.DefaultIfEmpty(),
                    (x, r) => new AgentMasterDto
                    {
                        AgentId = x.a.AgentId,
                        AgentCode = x.a.AgentCode,
                        FullName = x.a.FullName,
                        DateOfBirth = x.a.DateOfBirth,
                        GenderId = x.a.GenderId,
                        GenderName = x.g.GenderName,
                        RMId = x.a.RMId ?? 0,
                        RMName = r != null ? r.FullName : null,
                        Address = x.a.Address,
                        State = x.a.State,
                        Pincode = x.a.Pincode,
                        MobileNumber = x.a.MobileNumber,
                        EmailAddress = x.a.EmailAddress,
                        DateJoined = x.a.DateJoined,
                        Role = x.a.Role,
                        Branch = x.a.Branch,
                        IsActive = x.a.IsActive,
                        CreatedBy = x.a.CreatedBy,
                        CreatedAt = x.a.CreatedAt,
                        ModifiedBy = x.a.ModifiedBy,
                        ModifiedAt = x.a.ModifiedAt,
                        AadhaarCardPath = x.a.AadhaarCardPath,
                        BankAccountNumber = x.a.BankAccountNumber,
                        IFSCCode = x.a.IFSCCode,
                        ProfileImagePath = x.a.ProfileImagePath
                    })
                .ToListAsync();

            return Ok(agentList);
        }

        // GET: api/AgentMaster/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<AgentMasterDto>> GetAgentById(long id)
        {
            var agent = await _context.AgentMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AgentId == id);

            if (agent == null)
            {
                return NotFound(new { Message = $"Agent with Id {id} not found." });
            }

            var gender = await _context.GenderMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.GenderId == agent.GenderId);

            var rm = agent.RMId.HasValue
                ? await _context.RMMasters.AsNoTracking().FirstOrDefaultAsync(r => r.RMId == agent.RMId)
                : null;

            var agentDto = new AgentMasterDto
            {
                AgentId = agent.AgentId,
                AgentCode = agent.AgentCode,
                FullName = agent.FullName,
                DateOfBirth = agent.DateOfBirth,
                GenderId = agent.GenderId,
                GenderName = gender?.GenderName,
                RMId = agent.RMId ?? 0,
                RMName = rm?.FullName,
                Address = agent.Address,
                State = agent.State,
                Pincode = agent.Pincode,
                MobileNumber = agent.MobileNumber,
                EmailAddress = agent.EmailAddress,
                DateJoined = agent.DateJoined,
                Role = agent.Role,
                Branch = agent.Branch,
                IsActive = agent.IsActive,
                CreatedBy = agent.CreatedBy,
                CreatedAt = agent.CreatedAt,
                ModifiedBy = agent.ModifiedBy,
                ModifiedAt = agent.ModifiedAt,
                AadhaarCardPath = agent.AadhaarCardPath,
                BankAccountNumber = agent.BankAccountNumber,
                IFSCCode = agent.IFSCCode,
                ProfileImagePath = agent.ProfileImagePath
            };

            return Ok(agentDto);
        }

        // POST: api/AgentMaster
        [HttpPost]
        public async Task<ActionResult<AgentMasterDto>> CreateAgent([FromBody] AgentMasterDto agentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var genderExists = await _context.GenderMasters
                .AsNoTracking()
                .AnyAsync(g => g.GenderId == agentDto.GenderId);

            if (!genderExists)
            {
                return BadRequest(new { Message = $"GenderId {agentDto.GenderId} does not exist." });
            }

            var rmExists = await _context.RMMasters
                .AsNoTracking()
                .AnyAsync(r => r.RMId == agentDto.RMId);

            if (!rmExists)
            {
                return BadRequest(new { Message = $"RMId {agentDto.RMId} does not exist." });
            }

            var newAgent = new AgentMaster
            {
                FullName = agentDto.FullName.Trim(),
                DateOfBirth = agentDto.DateOfBirth,
                GenderId = agentDto.GenderId,
                RMId = agentDto.RMId,
                Address = agentDto.Address.Trim(),
                State = agentDto.State.Trim(),
                Pincode = agentDto.Pincode.Trim(),
                MobileNumber = agentDto.MobileNumber.Trim(),
                EmailAddress = agentDto.EmailAddress?.Trim(),
                DateJoined = agentDto.DateJoined,
                Role = agentDto.Role.Trim(),
                Branch = agentDto.Branch.Trim(),
                IsActive = agentDto.IsActive,
                CreatedBy = agentDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null,
                // AadhaarCardPath and ProfileImagePath are intentionally NOT set here —
                // they are populated via the dedicated upload endpoints below.
                BankAccountNumber = string.IsNullOrWhiteSpace(agentDto.BankAccountNumber) ? null : agentDto.BankAccountNumber.Trim(),
                IFSCCode = string.IsNullOrWhiteSpace(agentDto.IFSCCode) ? null : agentDto.IFSCCode.Trim().ToUpperInvariant()
            };

            // AgentCode is system-generated (AG0001, AG0002, ...). Retry a few times in case of a
            // concurrent create colliding on the unique AgentCode index, regenerating the next code each time.
            var attemptsRemaining = AgentCodeGenerationMaxRetries;

            while (true)
            {
                newAgent.AgentCode = await GenerateNextAgentCodeAsync();
                _context.AgentMasters.Add(newAgent);

                try
                {
                    await _context.SaveChangesAsync();
                    break;
                }
                catch (DbUpdateException) when (attemptsRemaining > 1)
                {
                    _context.Entry(newAgent).State = EntityState.Detached;
                    attemptsRemaining--;
                }
            }

            agentDto.AgentCode = newAgent.AgentCode;
            agentDto.AgentId = newAgent.AgentId;
            agentDto.CreatedAt = newAgent.CreatedAt;
            agentDto.BankAccountNumber = newAgent.BankAccountNumber;
            agentDto.IFSCCode = newAgent.IFSCCode;

            return CreatedAtAction(nameof(GetAgentById), new { id = newAgent.AgentId }, agentDto);
        }

        // PUT: api/AgentMaster/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateAgent(long id, [FromBody] AgentMasterDto agentDto)
        {
            if (id != agentDto.AgentId)
            {
                return BadRequest(new { Message = "AgentId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingAgent = await _context.AgentMasters.FirstOrDefaultAsync(a => a.AgentId == id);

            if (existingAgent == null)
            {
                return NotFound(new { Message = $"Agent with Id {id} not found." });
            }

            var genderExists = await _context.GenderMasters
                .AsNoTracking()
                .AnyAsync(g => g.GenderId == agentDto.GenderId);

            if (!genderExists)
            {
                return BadRequest(new { Message = $"GenderId {agentDto.GenderId} does not exist." });
            }

            var rmExists = await _context.RMMasters
                .AsNoTracking()
                .AnyAsync(r => r.RMId == agentDto.RMId);

            if (!rmExists)
            {
                return BadRequest(new { Message = $"RMId {agentDto.RMId} does not exist." });
            }

            // AgentCode is system-generated and immutable — not accepted or checked on update.

            existingAgent.FullName = agentDto.FullName.Trim();
            existingAgent.DateOfBirth = agentDto.DateOfBirth;
            existingAgent.GenderId = agentDto.GenderId;
            existingAgent.RMId = agentDto.RMId;
            existingAgent.Address = agentDto.Address.Trim();
            existingAgent.State = agentDto.State.Trim();
            existingAgent.Pincode = agentDto.Pincode.Trim();
            existingAgent.MobileNumber = agentDto.MobileNumber.Trim();
            existingAgent.EmailAddress = agentDto.EmailAddress?.Trim();
            existingAgent.DateJoined = agentDto.DateJoined;
            existingAgent.Role = agentDto.Role.Trim();
            existingAgent.Branch = agentDto.Branch.Trim();
            existingAgent.IsActive = agentDto.IsActive;
            existingAgent.BankAccountNumber = string.IsNullOrWhiteSpace(agentDto.BankAccountNumber) ? null : agentDto.BankAccountNumber.Trim();
            existingAgent.IFSCCode = string.IsNullOrWhiteSpace(agentDto.IFSCCode) ? null : agentDto.IFSCCode.Trim().ToUpperInvariant();
            existingAgent.ModifiedBy = agentDto.ModifiedBy;
            existingAgent.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update
            // AadhaarCardPath / ProfileImagePath intentionally not touched here —
            // updated only via the dedicated upload endpoints below.

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var stillExists = await _context.AgentMasters.AnyAsync(a => a.AgentId == id);
                if (!stillExists)
                {
                    return NotFound(new { Message = $"Agent with Id {id} not found." });
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/AgentMaster/5/upload-aadhaar
        [HttpPost("{id:long}/upload-aadhaar")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadAadhaarCard(long id, [FromForm] IFormFile file)
        {
            var agent = await _context.AgentMasters.FirstOrDefaultAsync(a => a.AgentId == id);

            if (agent == null)
            {
                return NotFound(new { Message = $"Agent with Id {id} not found." });
            }

            var validationError = ValidateUploadedFile(file, AadhaarAllowedExtensions);
            if (validationError != null)
            {
                return BadRequest(new { Message = validationError });
            }

            var relativePath = await SaveAgentFileAsync(file, id, "aadhaar");

            agent.AadhaarCardPath = relativePath;
            agent.ModifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Aadhaar card uploaded successfully.", AadhaarCardPath = relativePath });
        }

        // POST: api/AgentMaster/5/upload-profile-image
        [HttpPost("{id:long}/upload-profile-image")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadProfileImage(long id, [FromForm] IFormFile file)
        {
            var agent = await _context.AgentMasters.FirstOrDefaultAsync(a => a.AgentId == id);

            if (agent == null)
            {
                return NotFound(new { Message = $"Agent with Id {id} not found." });
            }

            var validationError = ValidateUploadedFile(file, ProfileImageAllowedExtensions);
            if (validationError != null)
            {
                return BadRequest(new { Message = validationError });
            }

            var relativePath = await SaveAgentFileAsync(file, id, "profile");

            agent.ProfileImagePath = relativePath;
            agent.ModifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Profile image uploaded successfully.", ProfileImagePath = relativePath });
        }

        // Generates the next sequential AgentCode (e.g. AG0001, AG0002, ...) by finding the
        // highest existing numeric suffix among codes with the AG prefix and incrementing it.
        private async Task<string> GenerateNextAgentCodeAsync()
        {
            var existingCodes = await _context.AgentMasters
                .AsNoTracking()
                .Where(a => a.AgentCode.StartsWith(AgentCodePrefix))
                .Select(a => a.AgentCode)
                .ToListAsync();

            var maxNumber = 0;

            foreach (var code in existingCodes)
            {
                var numericPart = code.Substring(AgentCodePrefix.Length);
                if (int.TryParse(numericPart, out var number) && number > maxNumber)
                {
                    maxNumber = number;
                }
            }

            var nextNumber = maxNumber + 1;
            return AgentCodePrefix + nextNumber.ToString(new string('0', AgentCodeNumberPadding));
        }

        // Validates presence, size, and extension of an uploaded file
        private static string? ValidateUploadedFile(IFormFile file, string[] allowedExtensions)
        {
            if (file == null || file.Length == 0)
            {
                return "No file was uploaded.";
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return "File size exceeds the 5 MB limit.";
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                return $"Invalid file type. Allowed types: {string.Join(", ", allowedExtensions)}.";
            }

            return null;
        }

        // Saves an uploaded file under wwwroot/uploads/agents/{agentId}/{category}/ and returns the relative path stored in DB
        private async Task<string> SaveAgentFileAsync(IFormFile file, long agentId, string category)
        {
            var webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var folderRelativePath = Path.Combine("uploads", "agents", agentId.ToString(), category);
            var folderFullPath = Path.Combine(webRootPath, folderRelativePath);

            Directory.CreateDirectory(folderFullPath);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{category}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
            var fullPath = Path.Combine(folderFullPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Store forward-slash relative path (from wwwroot) so it can be served directly as a static file URL
            var relativePath = Path.Combine(folderRelativePath, fileName).Replace("\\", "/");
            return "/" + relativePath;
        }

        // DELETE: api/AgentMaster/5 (hard delete)
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAgent(long id)
        {
            var agent = await _context.AgentMasters.FirstOrDefaultAsync(a => a.AgentId == id);

            if (agent == null)
            {
                return NotFound(new { Message = $"Agent with Id {id} not found." });
            }

            _context.AgentMasters.Remove(agent);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}