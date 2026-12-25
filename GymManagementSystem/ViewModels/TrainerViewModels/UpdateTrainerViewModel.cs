using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class UpdateTrainerViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid 11-digit Egyptian number (010/011/012/015).")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialty is required.")]
        [Display(Name = "Specialty")]
        public Speciality Speciality { get; set; }

        [Required(ErrorMessage = "Building number is required.")]
        [Range(1, 10000, ErrorMessage = "Building number must be positive.")]
        [Display(Name = "Building #")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(100)]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;
    }
}
