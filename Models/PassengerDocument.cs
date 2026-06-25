using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PassportDocumentExtractor.Models
{
    public class PassengerDocument
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("PassportMaster")]
        public int PassportMasterId { get; set; }

        [Required]
        public string DocumentType { get; set; } = string.Empty; // E-Ticket, Visa, Insurance

        [Required]
        public string DocumentName { get; set; } = string.Empty;

        public string? FirstName { get; set; }

        public string? MiddleName { get; set; }

        public string? LastName { get; set; }

        public string? DocumentNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime? IssueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }

        public string? DocumentImagePath { get; set; }

        public string? ExtractedData { get; set; }

        public string? DiscrepancyNotes { get; set; }

        public bool HasDiscrepancy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }

        // Navigation property
        [ForeignKey("PassportMasterId")]
        public virtual PassportMaster? PassportMaster { get; set; }
    }
}
