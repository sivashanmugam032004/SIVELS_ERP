using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class GenderMasterDto
    {
        public int GenderId { get; set; }

        [Required(ErrorMessage = "GenderCode is required.")]
        [StringLength(10, ErrorMessage = "GenderCode cannot exceed 10 characters.")]
        public string GenderCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "GenderName is required.")]
        [StringLength(50, ErrorMessage = "GenderName cannot exceed 50 characters.")]
        public string GenderName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}