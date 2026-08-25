using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class DistrictMasterDto
    {
        public int DistrictId { get; set; }

        [Required(ErrorMessage = "StateId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "StateId must be a valid state reference.")]
        public int StateId { get; set; }

        [Required(ErrorMessage = "DistrictCode is required.")]
        [StringLength(20, ErrorMessage = "DistrictCode cannot exceed 20 characters.")]
        public string DistrictCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "DistrictName is required.")]
        [StringLength(100, ErrorMessage = "DistrictName cannot exceed 100 characters.")]
        public string DistrictName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}