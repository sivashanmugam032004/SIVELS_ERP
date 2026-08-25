using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class StatusRoleMaster
    {
        [Key]
        public int StatusRoleId { get; set; }

        [Required]
        [StringLength(100)]
        public string RoleName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string RoleCode { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public int? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}