
using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models.ViewModels
{
    public class RegisterScootyViewModel
    {
        [Required(ErrorMessage = "Registration number is required.")]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company is required.")]
        public string Company { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model is required.")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter manufacturing year.")]
        [Range(1950, 2026, ErrorMessage = "Enter a valid year.")]
        public int Year { get; set; }

        public string? Color { get; set; }

        [Required(ErrorMessage = "Please enter current mileage.")]
        [Range(0, 1000000, ErrorMessage = "Enter valid mileage.")]
        public decimal CurrentMileage { get; set; }

        [Required]
        public string SaleStatus { get; set; } = "Not For Sale";
    }
}

