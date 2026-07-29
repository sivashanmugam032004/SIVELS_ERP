using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.API.Models
{
    [Table("RolePermissions")]
    public class RolePermission
    {
        public int PermissionId { get; set; }
        public int RoleId { get; set; }
    }
}