using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models.ViewModels
{
    public class MileageRecordViewModel
    {
        public int Id { get; set; }

        [Required]
        public int ScootyId { get; set; }

        [Required(ErrorMessage = "Please select a reading date.")]
        public DateTime ReadingDate { get; set; } = DateTime.Today;

        [Range(0, 1000000, ErrorMessage = "Enter a valid mileage reading.")]
        public decimal Mileage { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}