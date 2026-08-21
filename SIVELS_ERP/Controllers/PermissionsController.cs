using ERP.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PermissionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Permissions/list
        [HttpGet("list")]
        public async Task<IActionResult> GetPermissions()
        {
            var permissions = await _context.Permissions
                .Select(permission => new
                {
                    permission.Id,
                    permission.Name,
                    permission.Description,
                    permission.MenuName,
                    permission.ControllerName,
                    permission.ActionType
                })
                .ToListAsync();

            return Ok(permissions);
        }

        // GET: api/Permissions/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPermission(int id)
        {
            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null) return NotFound();
            return Ok(permission);
        }

        // POST: api/Permissions/create
        [HttpPost("create")]
        public async Task<IActionResult> CreatePermission(Permission dto)
        {
            var permission = new Permission
            {
                Name = dto.Name,
                Description = dto.Description,
                MenuName = dto.MenuName,
                ControllerName = dto.ControllerName,
                ActionType = dto.ActionType
            };

            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            return Ok(new { status = true, message = "Permission Created Successfully" });
        }

        // PUT: api/Permissions/update/5
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdatePermission(int id, Permission dto)
        {
            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null) return NotFound();

            permission.Name = dto.Name;
            permission.Description = dto.Description;
            permission.MenuName = dto.MenuName;
            permission.ControllerName = dto.ControllerName;
            permission.ActionType = dto.ActionType;

            await _context.SaveChangesAsync();
            return Ok(new { status = true, message = "Permission Updated Successfully" });
        }

        // DELETE: api/Permissions/delete/5
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeletePermission(int id)
        {
            var permission = await _context.Permissions.FindAsync(id);

            if (permission == null)
                return NotFound(new
                {
                    status = false,
                    message = "Permission not found"
                });

            // Delete all RolePermission mappings first
            var rolePermissions = await _context.RolePermissions
                .Where(rolePermission => rolePermission.PermissionId == id)
                .ToListAsync();

            if (rolePermissions.Any())
            {
                _context.RolePermissions.RemoveRange(rolePermissions);
                await _context.SaveChangesAsync();
            }

            // Delete the Permission
            _context.Permissions.Remove(permission);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                status = true,
                message = "Permission Deleted Successfully"
            });
        }
    }
}