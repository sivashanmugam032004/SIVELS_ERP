using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class EmploymentTypeDto
    {
        public int EmploymentTypeId { get; set; }

        [Required(ErrorMessage = "EmploymentCode is required.")]
        [StringLength(30, ErrorMessage = "EmploymentCode cannot exceed 30 characters.")]
        public string EmploymentCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "EmploymentTypeName is required.")]
        [StringLength(100, ErrorMessage = "EmploymentTypeName cannot exceed 100 characters.")]
        public string EmploymentTypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}