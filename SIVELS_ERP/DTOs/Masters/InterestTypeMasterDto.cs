using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class InterestTypeMasterDto
    {
        public int InterestTypeId { get; set; }

        [Required(ErrorMessage = "Interest type name is required.")]
        [StringLength(50, ErrorMessage = "Interest type name cannot exceed 50 characters.")]
        public string InterestTypeName { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Interest type code cannot exceed 20 characters.")]
        public string? InterestTypeCode { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}