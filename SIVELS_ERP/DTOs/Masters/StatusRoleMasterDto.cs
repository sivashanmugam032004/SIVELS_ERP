using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class StatusRoleMasterDto
    {
        public int StatusRoleId { get; set; }

        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(100, ErrorMessage = "Role name cannot exceed 100 characters.")]
        public string RoleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role code is required.")]
        [StringLength(50, ErrorMessage = "Role code cannot exceed 50 characters.")]
        public string RoleCode { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public int? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}