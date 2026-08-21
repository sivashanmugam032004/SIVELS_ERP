using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models;
using SIVELS_ERP.DTOs;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var customer = await _context.CustomerMasters.FindAsync(id);
            if (customer == null) return NotFound();
            return Ok(customer);
        }

        // GET: api/customer/by-user/5
        // Looks up a customer profile by UserId instead of CustomerId.
        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetProfileByUserId(int userId)
        {
            var customerProfile = await _context.CustomerMasters
                .FirstOrDefaultAsync(customerMaster => customerMaster.UserId == userId);

            if (customerProfile == null) return NotFound();
            return Ok(customerProfile);
        }
    }
}