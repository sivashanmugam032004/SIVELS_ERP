using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CityController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CityController> _logger;

        public CityController(ApplicationDbContext context, ILogger<CityController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/City
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityDto>>> GetAllCities()
        {
            var cityList = await _context.Cities
                .AsNoTracking()
                .Select(c => new CityDto
                {
                    CityId = c.CityId,
                    DistrictId = c.DistrictId ?? 0,
                    StateId = c.StateId ?? 0,
                    CityCode = c.CityCode ?? string.Empty,
                    CityName = c.CityName ?? string.Empty,
                    Pincode = c.Pincode,
                    IsMetro = c.IsMetro ?? false,
                    IsActive = c.IsActive ?? false,
                    CreatedBy = c.CreatedBy,
                    CreatedAt = c.CreatedAt,
                    ModifiedBy = c.ModifiedBy,
                    ModifiedAt = c.ModifiedAt
                })
                .ToListAsync();

            return Ok(cityList);
        }

        // GET: api/City/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CityDto>> GetCityById(int id)
        {
            var city = await _context.Cities
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CityId == id);

            if (city == null)
            {
                return NotFound(new { Message = $"City with Id {id} not found." });
            }

            var cityDto = new CityDto
            {
                CityId = city.CityId,
                DistrictId = city.DistrictId ?? 0,
                StateId = city.StateId ?? 0,
                CityCode = city.CityCode ?? string.Empty,
                CityName = city.CityName ?? string.Empty,
                Pincode = city.Pincode,
                IsMetro = city.IsMetro ?? false,
                IsActive = city.IsActive ?? false,
                CreatedBy = city.CreatedBy,
                CreatedAt = city.CreatedAt,
                ModifiedBy = city.ModifiedBy,
                ModifiedAt = city.ModifiedAt
            };

            return Ok(cityDto);
        }

        // POST: api/City
        [HttpPost]
        public async Task<ActionResult<CityDto>> CreateCity([FromBody] CityDto cityDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateCityCode = await _context.Cities
                .AsNoTracking()
                .AnyAsync(c => c.CityCode == cityDto.CityCode);

            if (isDuplicateCityCode)
            {
                return Conflict(new { Message = $"CityCode '{cityDto.CityCode}' already exists." });
            }

            var newCity = new City
            {
                DistrictId = cityDto.DistrictId,
                StateId = cityDto.StateId,
                CityCode = cityDto.CityCode.Trim(),
                CityName = cityDto.CityName.Trim(),
                Pincode = cityDto.Pincode?.Trim(),
                IsMetro = cityDto.IsMetro,
                IsActive = cityDto.IsActive,
                CreatedBy = cityDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.Cities.Add(newCity);
            await _context.SaveChangesAsync();

            cityDto.CityId = newCity.CityId;
            cityDto.CreatedAt = newCity.CreatedAt;

            return CreatedAtAction(nameof(GetCityById), new { id = newCity.CityId }, cityDto);
        }

        // PUT: api/City/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCity(int id, [FromBody] CityDto cityDto)
        {
            if (id != cityDto.CityId)
            {
                return BadRequest(new { Message = "CityId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingCity = await _context.Cities.FirstOrDefaultAsync(c => c.CityId == id);

            if (existingCity == null)
            {
                return NotFound(new { Message = $"City with Id {id} not found." });
            }

            var isDuplicateCityCode = await _context.Cities
                .AsNoTracking()
                .AnyAsync(c => c.CityCode == cityDto.CityCode && c.CityId != id);

            if (isDuplicateCityCode)
            {
                return Conflict(new { Message = $"CityCode '{cityDto.CityCode}' already exists." });
            }

            existingCity.DistrictId = cityDto.DistrictId;
            existingCity.StateId = cityDto.StateId;
            existingCity.CityCode = cityDto.CityCode.Trim();
            existingCity.CityName = cityDto.CityName.Trim();
            existingCity.Pincode = cityDto.Pincode?.Trim();
            existingCity.IsMetro = cityDto.IsMetro;
            existingCity.IsActive = cityDto.IsActive;
            existingCity.ModifiedBy = cityDto.ModifiedBy;
            existingCity.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var stillExists = await _context.Cities.AnyAsync(c => c.CityId == id);
                if (!stillExists)
                {
                    return NotFound(new { Message = $"City with Id {id} not found." });
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/City/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            var city = await _context.Cities.FirstOrDefaultAsync(c => c.CityId == id);

            if (city == null)
            {
                return NotFound(new { Message = $"City with Id {id} not found." });
            }

            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}