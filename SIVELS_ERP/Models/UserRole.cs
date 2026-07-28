using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.API.Models
{
    [Table("UserRoles")]
    public class UserRole
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}