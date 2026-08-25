using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class StatusMasterDto
    {
        public int StatusId { get; set; }

        [Required(ErrorMessage = "Status code is required.")]
        [StringLength(50, ErrorMessage = "Status code cannot exceed 50 characters.")]
        public string StatusCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status name is required.")]
        [StringLength(100, ErrorMessage = "Status name cannot exceed 100 characters.")]
        public string StatusName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public int? DisplayOrder { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}