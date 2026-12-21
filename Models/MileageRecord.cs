using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models
{
    public class MileageRecord
    {
        public int Id { get; set; }

        [Required]
        public int ScootyId { get; set; }

        public Scooty? Scooty { get; set; }

        [Required]
        public DateTime ReadingDate { get; set; }

        [Range(0, 1000000)]
        public decimal Mileage { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}