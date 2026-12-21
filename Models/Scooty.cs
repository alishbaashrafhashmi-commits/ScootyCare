
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Scotty_Care.Models
{
    public class Scooty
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

        [Required]
        public string OwnerId { get; set; } = string.Empty;

        public IdentityUser? Owner { get; set; }
    }
}
