using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PassportDocumentExtractor.Models
{
    public class PassportMaster
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ProjectName { get; set; } = string.Empty;

        [Required]
        public string PassportNumber { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        [Required]
        public string LastName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string Nationality { get; set; } = string.Empty;

        public string? PlaceOfBirth { get; set; }

        public string? FatherName { get; set; }

        public string? MotherName { get; set; }

        public string? SpouseName { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Country { get; set; }

        public string? PostalCode { get; set; }

        public string? PassportImagePath { get; set; }

        public string? OcrJsonData { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }

        // Navigation property
        public virtual ICollection<PassengerDocument> PassengerDocuments { get; set; } = new List<PassengerDocument>();
    }
}
