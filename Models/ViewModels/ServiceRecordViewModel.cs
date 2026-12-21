
using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models.ViewModels
{
    public class ServiceRecordViewModel
    {
        [Required]
        public int ScootyId { get; set; }

        [Required(ErrorMessage = "Please select service date.")]
        public DateTime ServiceDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Please enter service type.")]
        public string ServiceType { get; set; } = string.Empty;

        [Range(0, 10000000, ErrorMessage = "Enter a valid cost.")]
        public decimal Cost { get; set; }

        [Range(0, 1000000, ErrorMessage = "Enter valid mileage.")]
        public decimal Mileage { get; set; }

        public string? Description { get; set; }
    }
}
