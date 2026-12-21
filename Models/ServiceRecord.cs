
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Scotty_Care.Models
{
    public class ServiceRecord
    {
        public int Id { get; set; }

        [Required]
        public int ScootyId { get; set; }

        public Scooty? Scooty { get; set; }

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
