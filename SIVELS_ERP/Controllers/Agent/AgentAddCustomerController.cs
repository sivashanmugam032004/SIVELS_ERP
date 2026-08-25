using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.DTOs.Agent;
using SIVELS_ERP.Models.Agent;

namespace SIVELS_ERP.Controllers.Agent
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentAddCustomerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AgentAddCustomerController> _logger;

        public AgentAddCustomerController(ApplicationDbContext context, ILogger<AgentAddCustomerController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/AgentAddCustomer
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AgentAddCustomerDto>>> GetAllCustomers()
        {
            var customerList = await _context.AgentAddCustomers
                .AsNoTracking()
                .Select(c => new AgentAddCustomerDto
                {
                    AgentCustomerId = c.AgentCustomerId,
                    AgentId = c.AgentId,
                    FullName = c.FullName,
                    MobileNumber = c.MobileNumber,
                    Email = c.Email,
                    EmploymentTypeId = c.EmploymentTypeId,
                    LoanPurposeId = c.LoanPurposeId,
                    ExpectedLoanAmount = c.ExpectedLoanAmount,
                    Remarks = c.Remarks,
                    Status = c.Status,
                    IsActive = c.IsActive,
                    CreatedBy = c.CreatedBy,
                    CreatedAt = c.CreatedAt,
                    ModifiedBy = c.ModifiedBy,
                    ModifiedAt = c.ModifiedAt
                })
                .ToListAsync();

            // Resolve lookup names in-memory (kept simple; can be optimized with joins if needed)
            var agentIds = customerList.Select(c => c.AgentId).Distinct().ToList();
            var employmentTypeIds = customerList.Select(c => c.EmploymentTypeId).Distinct().ToList();
            var loanPurposeIds = customerList.Select(c => c.LoanPurposeId).Distinct().ToList();

            var agents = await _context.AgentMasters
                .AsNoTracking()
                .Where(a => agentIds.Contains(a.AgentId))
                .ToDictionaryAsync(a => a.AgentId, a => a.FullName);

            var employmentTypes = await _context.EmploymentTypes
                .AsNoTracking()
                .Where(e => employmentTypeIds.Contains(e.EmploymentTypeId))
                .ToDictionaryAsync(e => e.EmploymentTypeId, e => e.EmploymentTypeName);

            var loanPurposes = await _context.LoanPurposeMasters
                .AsNoTracking()
                .Where(lp => loanPurposeIds.Contains(lp.LoanPurposeId))
                .ToDictionaryAsync(lp => lp.LoanPurposeId, lp => lp.PurposeName);

            foreach (var customer in customerList)
            {
                customer.AgentName = agents.TryGetValue(customer.AgentId, out var agentName) ? agentName : null;
                customer.EmploymentTypeName = employmentTypes.TryGetValue(customer.EmploymentTypeId, out var empName) ? empName : null;
                customer.LoanPurposeName = loanPurposes.TryGetValue(customer.LoanPurposeId, out var purposeName) ? purposeName : null;
            }

            return Ok(customerList);
        }

        // GET: api/AgentAddCustomer/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<AgentAddCustomerDto>> GetCustomerById(long id)
        {
            var customer = await _context.AgentAddCustomers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.AgentCustomerId == id);

            if (customer == null)
            {
                return NotFound(new { Message = $"Customer with Id {id} not found." });
            }

            var agent = await _context.AgentMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AgentId == customer.AgentId);

            var employmentType = await _context.EmploymentTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmploymentTypeId == customer.EmploymentTypeId);

            var loanPurpose = await _context.LoanPurposeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(lp => lp.LoanPurposeId == customer.LoanPurposeId);

            var customerDto = new AgentAddCustomerDto
            {
                AgentCustomerId = customer.AgentCustomerId,
                AgentId = customer.AgentId,
                FullName = customer.FullName,
                MobileNumber = customer.MobileNumber,
                Email = customer.Email,
                EmploymentTypeId = customer.EmploymentTypeId,
                LoanPurposeId = customer.LoanPurposeId,
                ExpectedLoanAmount = customer.ExpectedLoanAmount,
                Remarks = customer.Remarks,
                Status = customer.Status,
                IsActive = customer.IsActive,
                CreatedBy = customer.CreatedBy,
                CreatedAt = customer.CreatedAt,
                ModifiedBy = customer.ModifiedBy,
                ModifiedAt = customer.ModifiedAt,
                AgentName = agent?.FullName,
                EmploymentTypeName = employmentType?.EmploymentTypeName,
                LoanPurposeName = loanPurpose?.PurposeName
            };

            return Ok(customerDto);
        }

        // POST: api/AgentAddCustomer
        [HttpPost]
        public async Task<ActionResult<AgentAddCustomerDto>> CreateCustomer([FromBody] AgentAddCustomerDto customerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var agent = await _context.AgentMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AgentId == customerDto.AgentId);

            if (agent == null)
            {
                return BadRequest(new { Message = $"AgentId {customerDto.AgentId} does not exist." });
            }

            if (!agent.IsActive)
            {
                return BadRequest(new { Message = $"Agent '{agent.FullName}' is inactive. Cannot add a customer under an inactive agent." });
            }

            var employmentTypeExists = await _context.EmploymentTypes
                .AsNoTracking()
                .AnyAsync(e => e.EmploymentTypeId == customerDto.EmploymentTypeId);

            if (!employmentTypeExists)
            {
                return BadRequest(new { Message = $"EmploymentTypeId {customerDto.EmploymentTypeId} does not exist." });
            }

            var loanPurposeExists = await _context.LoanPurposeMasters
                .AsNoTracking()
                .AnyAsync(lp => lp.LoanPurposeId == customerDto.LoanPurposeId);

            if (!loanPurposeExists)
            {
                return BadRequest(new { Message = $"LoanPurposeId {customerDto.LoanPurposeId} does not exist." });
            }

            var newCustomer = new AgentAddCustomer
            {
                AgentId = customerDto.AgentId,
                FullName = customerDto.FullName.Trim(),
                MobileNumber = customerDto.MobileNumber.Trim(),
                Email = customerDto.Email?.Trim(),
                EmploymentTypeId = customerDto.EmploymentTypeId,
                LoanPurposeId = customerDto.LoanPurposeId,
                ExpectedLoanAmount = customerDto.ExpectedLoanAmount,
                Remarks = customerDto.Remarks?.Trim(),
                Status = string.IsNullOrWhiteSpace(customerDto.Status) ? "Draft" : customerDto.Status.Trim(),
                IsActive = customerDto.IsActive,
                CreatedBy = customerDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.AgentAddCustomers.Add(newCustomer);
            await _context.SaveChangesAsync();

            customerDto.AgentCustomerId = newCustomer.AgentCustomerId;
            customerDto.CreatedAt = newCustomer.CreatedAt;

            return CreatedAtAction(nameof(GetCustomerById), new { id = newCustomer.AgentCustomerId }, customerDto);
        }
    }
}