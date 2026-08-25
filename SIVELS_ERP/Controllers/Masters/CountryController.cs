using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CountryController> _logger;

        public CountryController(ApplicationDbContext context, ILogger<CountryController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Country
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryMasterDto>>> GetAllCountries()
        {
            var countryList = await _context.CountryMasters
                .AsNoTracking()
                .Select(c => new CountryMasterDto
                {
                    CountryId = c.CountryId,
                    CountryCode = c.CountryCode ?? string.Empty,
                    CountryName = c.CountryName ?? string.Empty,
                    Nationality = c.Nationality,
                    ISDCode = c.ISDCode,
                    CurrencyCode = c.CurrencyCode,
                    TimeZone = c.TimeZone,
                    IsActive = c.IsActive,
                    CreatedBy = c.CreatedBy,
                    CreatedDate = c.CreatedDate,
                    ModifiedBy = c.ModifiedBy,
                    ModifiedDate = c.ModifiedDate
                })
                .ToListAsync();

            return Ok(countryList);
        }

        // GET: api/Country/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CountryMasterDto>> GetCountryById(int id)
        {
            var country = await _context.CountryMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CountryId == id);

            if (country == null)
            {
                return NotFound(new { Message = $"Country with Id {id} not found." });
            }

            var countryDto = new CountryMasterDto
            {
                CountryId = country.CountryId,
                CountryCode = country.CountryCode ?? string.Empty,
                CountryName = country.CountryName ?? string.Empty,
                Nationality = country.Nationality,
                ISDCode = country.ISDCode,
                CurrencyCode = country.CurrencyCode,
                TimeZone = country.TimeZone,
                IsActive = country.IsActive,
                CreatedBy = country.CreatedBy,
                CreatedDate = country.CreatedDate,
                ModifiedBy = country.ModifiedBy,
                ModifiedDate = country.ModifiedDate
            };

            return Ok(countryDto);
        }

        // POST: api/Country
        [HttpPost]
        public async Task<ActionResult<CountryMasterDto>> CreateCountry([FromBody] CountryMasterDto countryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateCode = await _context.CountryMasters
                .AsNoTracking()
                .AnyAsync(c => c.CountryCode == countryDto.CountryCode);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"CountryCode '{countryDto.CountryCode}' already exists." });
            }

            var newCountry = new CountryMaster
            {
                CountryCode = countryDto.CountryCode.Trim(),
                CountryName = countryDto.CountryName.Trim(),
                Nationality = countryDto.Nationality?.Trim(),
                ISDCode = countryDto.ISDCode?.Trim(),
                CurrencyCode = countryDto.CurrencyCode?.Trim(),
                TimeZone = countryDto.TimeZone?.Trim(),
                IsActive = countryDto.IsActive,
                CreatedBy = countryDto.CreatedBy,
                CreatedDate = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedDate = null
            };

            _context.CountryMasters.Add(newCountry);
            await _context.SaveChangesAsync();

            countryDto.CountryId = newCountry.CountryId;
            countryDto.CreatedDate = newCountry.CreatedDate;

            return CreatedAtAction(nameof(GetCountryById), new { id = newCountry.CountryId }, countryDto);
        }

        // PUT: api/Country/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCountry(int id, [FromBody] CountryMasterDto countryDto)
        {
            if (id != countryDto.CountryId)
            {
                return BadRequest(new { Message = "CountryId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingCountry = await _context.CountryMasters.FirstOrDefaultAsync(c => c.CountryId == id);

            if (existingCountry == null)
            {
                return NotFound(new { Message = $"Country with Id {id} not found." });
            }

            var isDuplicateCode = await _context.CountryMasters
                .AsNoTracking()
                .AnyAsync(c => c.CountryCode == countryDto.CountryCode && c.CountryId != id);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"CountryCode '{countryDto.CountryCode}' already exists." });
            }

            existingCountry.CountryCode = countryDto.CountryCode.Trim();
            existingCountry.CountryName = countryDto.CountryName.Trim();
            existingCountry.Nationality = countryDto.Nationality?.Trim();
            existingCountry.ISDCode = countryDto.ISDCode?.Trim();
            existingCountry.CurrencyCode = countryDto.CurrencyCode?.Trim();
            existingCountry.TimeZone = countryDto.TimeZone?.Trim();
            existingCountry.IsActive = countryDto.IsActive;
            existingCountry.ModifiedBy = countryDto.ModifiedBy;
            existingCountry.ModifiedDate = DateTime.UtcNow;
            // CreatedBy / CreatedDate intentionally not overwritten on update

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Country/5 (hard delete)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var country = await _context.CountryMasters.FirstOrDefaultAsync(c => c.CountryId == id);

            if (country == null)
            {
                return NotFound(new { Message = $"Country with Id {id} not found." });
            }

            _context.CountryMasters.Remove(country);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}