using ERP.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserRolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/UserRoles/list
        // All UserId <-> RoleId mappings
        [HttpGet("list")]
        public async Task<IActionResult> GetUserRoles()
        {
            var userRoles = await _context.UserRoles
                .Select(userRole => new
                {
                    userRole.UserId,
                    userRole.RoleId
                })
                .ToListAsync();

            return Ok(userRoles);
        }

        // GET: api/UserRoles/user/5
        // Role IDs assigned to a given user
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetRolesForUser(int userId)
        {
            var roleIds = await _context.UserRoles
                .Where(userRole => userRole.UserId == userId)
                .Select(userRole => userRole.RoleId)
                .ToListAsync();

            return Ok(roleIds);
        }

        // GET: api/UserRoles/list/detailed
        // All mappings, with user name (from CustomerMaster) and role name joined in.
        // Read-only — does not touch User/CustomerMaster/UserController.
        [HttpGet("list/detailed")]
        public async Task<IActionResult> GetUserRolesDetailed()
        {
            var userRoles = await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                join customerMaster in _context.CustomerMasters on userRole.UserId equals customerMaster.UserId into customerJoin
                from customerMaster in customerJoin.DefaultIfEmpty()
                select new
                {
                    userRole.UserId,
                    UserName = customerMaster != null ? (customerMaster.FirstName + " " + customerMaster.LastName) : null,
                    userRole.RoleId,
                    RoleName = role.Name
                })
                .ToListAsync();

            return Ok(userRoles);
        }

        // GET: api/UserRoles/user/5/detailed
        // Roles assigned to a user, with role name and the user's name included.
        [HttpGet("user/{userId}/detailed")]
        public async Task<IActionResult> GetRolesForUserDetailed(int userId)
        {
            var customer = await _context.CustomerMasters
                .FirstOrDefaultAsync(customerMaster => customerMaster.UserId == userId);

            var roles = await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                where userRole.UserId == userId
                select new { role.Id, role.Name })
                .ToListAsync();

            return Ok(new
            {
                UserId = userId,
                UserName = customer != null ? $"{customer.FirstName} {customer.LastName}" : null,
                Roles = roles
            });
        }

        // GET: api/UserRoles/role/5
        // User IDs assigned to a given role
        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetUsersForRole(int roleId)
        {
            var userIds = await _context.UserRoles
                .Where(userRole => userRole.RoleId == roleId)
                .Select(userRole => userRole.UserId)
                .ToListAsync();

            return Ok(userIds);
        }

        // PUT: api/UserRoles/user/5
        // Replaces the user's role set with the given list of role IDs
        [HttpPut("user/{userId}")]
        public async Task<IActionResult> UpdateRolesForUser(int userId, [FromBody] List<int> roleIds)
        {
            // Validate role IDs exist
            var validRoleIds = await _context.Roles
                .Where(role => roleIds.Contains(role.Id))
                .Select(role => role.Id)
                .ToListAsync();

            if (validRoleIds.Count != roleIds.Distinct().Count())
                return BadRequest(new { status = false, message = "One or more Role IDs are invalid" });

            var existingLinks = _context.UserRoles.Where(userRole => userRole.UserId == userId);
            _context.UserRoles.RemoveRange(existingLinks);

            foreach (var roleId in roleIds.Distinct())
            {
                _context.UserRoles.Add(new UserRole
                {
                    UserId = userId,
                    RoleId = roleId
                });
            }

            await _context.SaveChangesAsync();
            return Ok(new { status = true, message = "User Roles Updated Successfully" });
        }

        // GET: api/UserRoles/user/5/permissions
        // Full permission list for a user, resolved via their roles.
        // UserRoles -> RolePermissions -> Permissions
        // This is what the dashboard calls right after login to know what to show.
        [HttpGet("user/{userId}/permissions")]
        public async Task<IActionResult> GetPermissionsForUser(int userId)
        {
            var roleIds = await _context.UserRoles
                .Where(userRole => userRole.UserId == userId)
                .Select(userRole => userRole.RoleId)
                .ToListAsync();

            if (!roleIds.Any())
                return Ok(new List<object>());

            var permissions = await (
                from rolePermission in _context.RolePermissions
                join permission in _context.Permissions on rolePermission.PermissionId equals permission.Id
                where roleIds.Contains(rolePermission.RoleId)
                select new
                {
                    permission.Id,
                    permission.Name,
                    permission.Description,
                    permission.MenuName,
                    permission.ControllerName,
                    permission.ActionType
                })
                .Distinct()
                .ToListAsync();

            return Ok(permissions);
        }

        // GET: api/UserRoles/user/5/permissions/detailed
        // Same as above but also returns the user's role names,
        // and groups permissions by MenuName so the frontend can build a sidebar directly.
        [HttpGet("user/{userId}/permissions/detailed")]
        public async Task<IActionResult> GetPermissionsForUserDetailed(int userId)
        {
            var customer = await _context.CustomerMasters
                .FirstOrDefaultAsync(customerMaster => customerMaster.UserId == userId);

            var roles = await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                where userRole.UserId == userId
                select new { role.Id, role.Name })
                .ToListAsync();

            var roleIds = roles.Select(role => role.Id).ToList();

            var permissions = await (
                from rolePermission in _context.RolePermissions
                join permission in _context.Permissions on rolePermission.PermissionId equals permission.Id
                where roleIds.Contains(rolePermission.RoleId)
                select new
                {
                    permission.Id,
                    permission.Name,
                    permission.Description,
                    permission.MenuName,
                    permission.ControllerName,
                    permission.ActionType
                })
                .Distinct()
                .ToListAsync();

            var menus = permissions
                .GroupBy(permission => permission.MenuName)
                .Select(group => new
                {
                    MenuName = group.Key,
                    Permissions = group.ToList()
                })
                .ToList();

            return Ok(new
            {
                UserId = userId,
                UserName = customer != null ? $"{customer.FirstName} {customer.LastName}" : null,
                Roles = roles,
                Menus = menus
            });
        }

        // DELETE: api/UserRoles/user/5/role/3
        // Removes a single role from a user
        [HttpDelete("user/{userId}/role/{roleId}")]
        public async Task<IActionResult> RemoveRoleFromUser(int userId, int roleId)
        {
            var link = await _context.UserRoles
                .FirstOrDefaultAsync(userRole => userRole.UserId == userId && userRole.RoleId == roleId);

            if (link == null) return NotFound();

            _context.UserRoles.Remove(link);
            await _context.SaveChangesAsync();

            return Ok(new { status = true, message = "Role Removed From User Successfully" });
        }
    }
}
