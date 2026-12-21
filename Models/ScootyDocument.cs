
using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models
{
    public class ScootyDocument
    {
        public int Id { get; set; }

        [Required]
        public int ScootyId { get; set; }

        public Scooty? Scooty { get; set; }

        [Required]
        [StringLength(100)]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string DocumentType { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string StoredFileName { get; set; } = string.Empty;

        public DateTime? ExpiryDate { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}
