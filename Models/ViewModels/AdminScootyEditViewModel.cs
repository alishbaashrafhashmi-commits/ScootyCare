
using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models.ViewModels
{
    public class AdminScootyEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required]
        public string Company { get; set; } = string.Empty;

        [Required]
        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public string? Color { get; set; }

        public decimal CurrentMileage { get; set; }

        public string SaleStatus { get; set; } = "Not For Sale";
    }
}
