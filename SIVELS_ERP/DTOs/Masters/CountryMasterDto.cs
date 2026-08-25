using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters.Dtos
{
    public class CountryMasterDto
    {
        public int CountryId { get; set; }

        [Required(ErrorMessage = "CountryCode is required.")]
        [StringLength(10, ErrorMessage = "CountryCode cannot exceed 10 characters.")]
        public string CountryCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "CountryName is required.")]
        [StringLength(100, ErrorMessage = "CountryName cannot exceed 100 characters.")]
        public string CountryName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Nationality cannot exceed 50 characters.")]
        public string? Nationality { get; set; }

        [StringLength(10, ErrorMessage = "ISDCode cannot exceed 10 characters.")]
        public string? ISDCode { get; set; }

        [StringLength(10, ErrorMessage = "CurrencyCode cannot exceed 10 characters.")]
        public string? CurrencyCode { get; set; }

        [StringLength(50, ErrorMessage = "TimeZone cannot exceed 50 characters.")]
        public string? TimeZone { get; set; }

        public bool IsActive { get; set; } = true;

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}