using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class RelationshipMasterDto
    {
        public int RelationshipId { get; set; }

        [Required(ErrorMessage = "Relationship code is required.")]
        [StringLength(30, ErrorMessage = "Relationship code cannot exceed 30 characters.")]
        public string RelationshipCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Relationship name is required.")]
        [StringLength(100, ErrorMessage = "Relationship name cannot exceed 100 characters.")]
        public string RelationshipName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "CreatedBy is required.")]
        public long CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}