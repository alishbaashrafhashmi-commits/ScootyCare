
using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models.ViewModels
{
    public class AdminServiceEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public DateTime ServiceDate { get; set; }

        [Required]
        [StringLength(100)]
        public string ServiceType { get; set; } = string.Empty;

        [Range(0, 10000000)]
        public decimal Cost { get; set; }

        [Range(0, 1000000)]
        public decimal Mileage { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }
    }
}
