using ERP.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Roles/list
        [HttpGet("list")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _context.Roles
                .Select(role => new
                {
                    role.Id,
                    role.Name
                })
                .ToListAsync();

            return Ok(roles);
        }

        // GET: api/Roles/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();
            return Ok(role);
        }

        // POST: api/Roles/create
        [HttpPost("create")]
        public async Task<IActionResult> CreateRole(Role dto)
        {
            var role = new Role
            {
                Name = dto.Name
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return Ok(new { status = true, message = "Role Created Successfully" });
        }

        // PUT: api/Roles/update/5
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateRole(int id, Role dto)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            role.Name = dto.Name;

            await _context.SaveChangesAsync();
            return Ok(new { status = true, message = "Role Updated Successfully" });
        }

        // DELETE: api/Roles/delete/5
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            // Remove dependent RolePermissions
            var rolePermissionLinks = _context.RolePermissions.Where(rolePermission => rolePermission.RoleId == id);
            _context.RolePermissions.RemoveRange(rolePermissionLinks);

            // Remove dependent UserRoles
            var userRoleLinks = _context.UserRoles.Where(userRole => userRole.RoleId == id);
            _context.UserRoles.RemoveRange(userRoleLinks);

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return Ok(new { status = true, message = "Role Deleted Successfully" });
        }

        // GET: api/Roles/5/permissions
        // Returns the list of Permission IDs currently assigned to this role
        [HttpGet("{id}/permissions")]
        public async Task<IActionResult> GetRolePermissions(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            var permissionIds = await _context.RolePermissions
                .Where(rolePermission => rolePermission.RoleId == id)
                .Select(rolePermission => rolePermission.PermissionId)
                .ToListAsync();

            return Ok(permissionIds);
        }

        // PUT: api/Roles/5/permissions
        // Replaces the role's permission set with the given list of permission IDs
        [HttpPut("{id}/permissions")]
        public async Task<IActionResult> UpdateRolePermissions(int id, [FromBody] List<int> permissionIds)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            // Remove existing assignments for this role
            var existingLinks = _context.RolePermissions.Where(rolePermission => rolePermission.RoleId == id);
            _context.RolePermissions.RemoveRange(existingLinks);

            // Add the new set
            foreach (var permissionId in permissionIds.Distinct())
            {
                _context.RolePermissions.Add(new RolePermission
                {
                    RoleId = id,
                    PermissionId = permissionId
                });
            }

            await _context.SaveChangesAsync();
            return Ok(new { status = true, message = "Role Permissions Updated Successfully" });
        }
    }
}