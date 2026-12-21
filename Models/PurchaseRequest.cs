
using System;
using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models
{
    public class PurchaseRequest
    {
        public int Id { get; set; }

        [Required]
        public int ScootyId { get; set; }
        public Scooty? Scooty { get; set; }

        [Required]
        public string BuyerId { get; set; } = string.Empty;

        [Required]
        public string OwnerId { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Message { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        public DateTime RequestDate { get; set; } = DateTime.Now;
    }
}

