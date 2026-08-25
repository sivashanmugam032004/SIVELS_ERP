using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class SourcingChannelMasterDto
    {
        public int SourcingChannelId { get; set; }

        [Required(ErrorMessage = "Sourcing channel code is required.")]
        [StringLength(30, ErrorMessage = "Sourcing channel code cannot exceed 30 characters.")]
        public string SourcingChannelCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sourcing channel name is required.")]
        [StringLength(100, ErrorMessage = "Sourcing channel name cannot exceed 100 characters.")]
        public string SourcingChannelName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "CreatedBy is required.")]
        public long CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}