using System.ComponentModel.DataAnnotations;

namespace SIVELS_ERP.Models.Masters
{
    public class TitleMasterDto
    {
        public int TitleID { get; set; }

        [Required(ErrorMessage = "Title name is required.")]
        [StringLength(50, ErrorMessage = "Title name cannot exceed 50 characters.")]
        public string TitleName { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Title code cannot exceed 20 characters.")]
        public string? TitleCode { get; set; }

        [Required(ErrorMessage = "CreatedBy is required.")]
        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}