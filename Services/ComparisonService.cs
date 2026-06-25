using PassportDocumentExtractor.Data;
using PassportDocumentExtractor.Models;
using System.Text.Json;

namespace PassportDocumentExtractor.Services
{
    public class ComparisonService : IComparisonService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ComparisonService> _logger;

        public ComparisonService(ApplicationDbContext context, ILogger<ComparisonService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ComparisonResult> CompareDocumentsAsync(int passportMasterId)
        {
            try
            {
                var passport = await _context.PassportMasters.FindAsync(passportMasterId);
                if (passport == null)
                    return new ComparisonResult();

                var documents = _context.PassengerDocuments
                    .Where(d => d.PassportMasterId == passportMasterId)
                    .ToList();

                var discrepancies = new List<DiscrepancyInfo>();
                foreach (var document in documents)
                {
                    discrepancies.AddRange(FindDiscrepancies(passport, document));
                }

                return new ComparisonResult
                {
                    PassportMaster = passport,
                    PassengerDocuments = documents,
                    Discrepancies = discrepancies
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error comparing documents: {ex.Message}");
                throw;
            }
        }

        public List<DiscrepancyInfo> FindDiscrepancies(PassportMaster passport, PassengerDocument document)
        {
            var discrepancies = new List<DiscrepancyInfo>();

            // Compare names
            if (!string.Equals(passport.FirstName, document.FirstName, StringComparison.OrdinalIgnoreCase))
            {
                discrepancies.Add(new DiscrepancyInfo
                {
                    Field = "FirstName",
                    PassportValue = passport.FirstName,
                    DocumentValue = document.FirstName ?? "N/A",
                    DocumentType = document.DocumentType,
                    Severity = 3
                });
            }

            if (!string.Equals(passport.LastName, document.LastName, StringComparison.OrdinalIgnoreCase))
            {
                discrepancies.Add(new DiscrepancyInfo
                {
                    Field = "LastName",
                    PassportValue = passport.LastName,
                    DocumentValue = document.LastName ?? "N/A",
                    DocumentType = document.DocumentType,
                    Severity = 3
                });
            }

            // Compare document numbers if applicable
            if (!string.IsNullOrEmpty(document.DocumentNumber) &&
                !string.Equals(passport.PassportNumber, document.DocumentNumber, StringComparison.OrdinalIgnoreCase))
            {
                discrepancies.Add(new DiscrepancyInfo
                {
                    Field = "DocumentNumber",
                    PassportValue = passport.PassportNumber,
                    DocumentValue = document.DocumentNumber,
                    DocumentType = document.DocumentType,
                    Severity = 2
                });
            }

            if (discrepancies.Count > 0)
            {
                document.HasDiscrepancy = true;
                document.DiscrepancyNotes = JsonSerializer.Serialize(discrepancies);
            }

            return discrepancies;
        }
    }
}
