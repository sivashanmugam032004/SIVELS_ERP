using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class StateDto
    {
        public int StateId { get; set; }

        [Required(ErrorMessage = "CountryId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "CountryId must be a valid country reference.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "StateCode is required.")]
        [StringLength(10, ErrorMessage = "StateCode cannot exceed 10 characters.")]
        public string StateCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "StateName is required.")]
        [StringLength(100, ErrorMessage = "StateName cannot exceed 100 characters.")]
        public string StateName { get; set; } = string.Empty;

        [StringLength(5, ErrorMessage = "GSTStateCode cannot exceed 5 characters.")]
        public string? GSTStateCode { get; set; }

        public bool IsActive { get; set; } = true;

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}