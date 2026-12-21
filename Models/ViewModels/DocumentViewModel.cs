
using System.ComponentModel.DataAnnotations;

namespace Scotty_Care.Models.ViewModels
{
    public class DocumentViewModel
    {
        public int Id { get; set; }

        [Required]
        public int ScootyId { get; set; }

        [Required(ErrorMessage = "Please enter document name.")]
        [StringLength(100)]
        public string DocumentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select document type.")]
        public string DocumentType { get; set; } = string.Empty;

        public DateTime? ExpiryDate { get; set; }

        [Required(ErrorMessage = "Please select a document file.")]
        public IFormFile? DocumentFile { get; set; }
    }
}
