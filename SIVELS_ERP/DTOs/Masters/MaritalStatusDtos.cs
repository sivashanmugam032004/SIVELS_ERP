using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class MaritalStatusMasterDto
    {
        public int MaritalStatusId { get; set; }

        [Required(ErrorMessage = "MaritalStatusCode is required.")]
        [StringLength(10, ErrorMessage = "MaritalStatusCode cannot exceed 10 characters.")]
        public string MaritalStatusCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "MaritalStatusName is required.")]
        [StringLength(50, ErrorMessage = "MaritalStatusName cannot exceed 50 characters.")]
        public string MaritalStatusName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}