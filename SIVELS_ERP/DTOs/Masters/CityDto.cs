using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class CityDto
    {
        public int CityId { get; set; }

        [Required(ErrorMessage = "DistrictId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "DistrictId must be a valid district reference.")]
        public int DistrictId { get; set; }

        [Required(ErrorMessage = "StateId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "StateId must be a valid state reference.")]
        public int StateId { get; set; }

        [Required(ErrorMessage = "CityCode is required.")]
        [StringLength(20, ErrorMessage = "CityCode cannot exceed 20 characters.")]
        public string CityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "CityName is required.")]
        [StringLength(100, ErrorMessage = "CityName cannot exceed 100 characters.")]
        public string CityName { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "Pincode cannot exceed 10 characters.")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "Pincode must contain digits only.")]
        public string? Pincode { get; set; }

        public bool IsMetro { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}