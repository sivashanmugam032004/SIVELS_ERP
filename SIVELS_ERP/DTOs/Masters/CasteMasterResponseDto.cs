// DTOs/Masters/CasteMasterDtos.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace SivelsERP.DTOs.Masters
{
    public class CasteMasterResponseDto
    {
        public int CasteId { get; set; }
        public int ReligionId { get; set; }
        public string ReligionName { get; set; }
        public string CasteCategory { get; set; }
        public string CasteName { get; set; }
        public string ReservationCategory { get; set; }
        public bool IsActive { get; set; }
        public string CasteCode { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }

    public class CreateCasteMasterDto
    {
        [Required(ErrorMessage = "Religion is required")]
        public int ReligionId { get; set; }

        [Required(ErrorMessage = "Caste category is required")]
        [MaxLength(50, ErrorMessage = "Caste category cannot exceed 50 characters")]
        public string CasteCategory { get; set; }

        [Required(ErrorMessage = "Caste name is required")]
        [MaxLength(100, ErrorMessage = "Caste name cannot exceed 100 characters")]
        public string CasteName { get; set; }

        [Required(ErrorMessage = "Reservation category is required")]
        [MaxLength(20, ErrorMessage = "Reservation category cannot exceed 20 characters")]
        public string ReservationCategory { get; set; }

        [Required(ErrorMessage = "Caste code is required")]
        [MaxLength(30, ErrorMessage = "Caste code cannot exceed 30 characters")]
        public string CasteCode { get; set; }

        [Required(ErrorMessage = "CreatedBy is required")]
        public long CreatedBy { get; set; }
    }

    public class UpdateCasteMasterDto
    {
        [Required(ErrorMessage = "Religion is required")]
        public int ReligionId { get; set; }

        [Required(ErrorMessage = "Caste category is required")]
        [MaxLength(50, ErrorMessage = "Caste category cannot exceed 50 characters")]
        public string CasteCategory { get; set; }

        [Required(ErrorMessage = "Caste name is required")]
        [MaxLength(100, ErrorMessage = "Caste name cannot exceed 100 characters")]
        public string CasteName { get; set; }

        [Required(ErrorMessage = "Reservation category is required")]
        [MaxLength(20, ErrorMessage = "Reservation category cannot exceed 20 characters")]
        public string ReservationCategory { get; set; }

        [Required(ErrorMessage = "Caste code is required")]
        [MaxLength(30, ErrorMessage = "Caste code cannot exceed 30 characters")]
        public string CasteCode { get; set; }

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "ModifiedBy is required")]
        public long ModifiedBy { get; set; }
    }
}