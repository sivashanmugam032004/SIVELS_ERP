using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.DTOs;
using SIVELS_ERP.Models;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/user/list
        // Returns all users with their linked customer profile (if any).
        [HttpGet("list")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Include(user => user.CustomerMaster)
                .Select(user => new
                {
                    user.UserId,
                    user.MobileNumber,
                    user.IsMobileVerified,
                    user.IsActive,
                    user.CreatedDate,
                    user.UpdatedDate,
                    CustomerName = user.CustomerMaster != null
                        ? user.CustomerMaster.FirstName + " " + user.CustomerMaster.LastName
                        : null
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest request)
        {
            var user = await _context.Users
                .Include(account => account.CustomerMaster)
                .FirstOrDefaultAsync(account => account.MobileNumber == request.MobileNumber);

            if (user == null)
                return NotFound(new { message = "No account found with this mobile number." });

            var response = new LoginResponseDto
            {
                Message = "Login successful",
                UserId = user.UserId,
                MobileNumber = user.MobileNumber,
                Customer = user.CustomerMaster != null ? new CustomerResponseDto
                {
                    CustomerId = user.CustomerMaster.CustomerId,
                    FirstName = user.CustomerMaster.FirstName,
                    LastName = user.CustomerMaster.LastName,
                    Email = user.CustomerMaster.Email,
                    MobileNumber = user.CustomerMaster.MobileNumber,
                    Gender = user.CustomerMaster.Gender,
                    MaritalStatus = user.CustomerMaster.MaritalStatus
                } : null
            };

            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CustomerRegistrationRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(account => account.MobileNumber == request.MobileNumber);

                if (existingUser != null)
                    return BadRequest(new { message = "Mobile number already registered." });

                var user = new User
                {
                    MobileNumber = request.MobileNumber,
                    IsMobileVerified = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var customer = new CustomerMaster
                {
                    UserId = user.UserId,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    DateOfBirth = request.DateOfBirth,
                    Gender = request.Gender,
                    MaritalStatus = request.MaritalStatus,
                    MobileNumber = request.MobileNumber,
                    Email = request.Email,
                    CurrentAddress = request.CurrentAddress,
                    PermanentAddress = request.PermanentAddress,
                    EmployerName = request.EmployerName,
                    Designation = request.Designation,
                    Salary = request.Salary,
                    GSTNumber = request.GSTNumber,
                    AnnualTurnover = request.AnnualTurnover,
                    NatureOfBusiness = request.NatureOfBusiness
                };

                _context.CustomerMasters.Add(customer);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Registration successful", userId = user.UserId, customerId = customer.CustomerId });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}