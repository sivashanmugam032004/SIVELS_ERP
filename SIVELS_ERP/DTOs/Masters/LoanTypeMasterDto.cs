using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class LoanTypeMasterDto
    {
        public long LoanTypeId { get; set; }

        [Required(ErrorMessage = "Type code is required.")]
        [StringLength(30, ErrorMessage = "Type code cannot exceed 30 characters.")]
        public string TypeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type name is required.")]
        [StringLength(100, ErrorMessage = "Type name cannot exceed 100 characters.")]
        public string TypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public long? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}