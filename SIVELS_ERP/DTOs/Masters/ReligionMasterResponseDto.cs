// DTOs/Masters/ReligionMasterDtos.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace SivelsERP.DTOs.Masters
{
    public class ReligionMasterResponseDto
    {
        public int ReligionId { get; set; }
        public string ReligionName { get; set; }
        public string ReligionCode { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }

    public class CreateReligionMasterDto
    {
        [Required(ErrorMessage = "Religion name is required")]
        [MaxLength(100, ErrorMessage = "Religion name cannot exceed 100 characters")]
        public string ReligionName { get; set; }

        [Required(ErrorMessage = "Religion code is required")]
        [MaxLength(30, ErrorMessage = "Religion code cannot exceed 30 characters")]
        public string ReligionCode { get; set; }

        [Required(ErrorMessage = "CreatedBy is required")]
        public long CreatedBy { get; set; }
    }

    public class UpdateReligionMasterDto
    {
        [Required(ErrorMessage = "Religion name is required")]
        [MaxLength(100, ErrorMessage = "Religion name cannot exceed 100 characters")]
        public string ReligionName { get; set; }

        [Required(ErrorMessage = "Religion code is required")]
        [MaxLength(30, ErrorMessage = "Religion code cannot exceed 30 characters")]
        public string ReligionCode { get; set; }

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "ModifiedBy is required")]
        public long ModifiedBy { get; set; }
    }
}