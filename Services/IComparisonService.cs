using PassportDocumentExtractor.Models;

namespace PassportDocumentExtractor.Services
{
    public class ComparisonResult
    {
        public PassportMaster PassportMaster { get; set; } = new();
        public List<PassengerDocument> PassengerDocuments { get; set; } = new();
        public List<DiscrepancyInfo> Discrepancies { get; set; } = new();
    }

    public class DiscrepancyInfo
    {
        public string Field { get; set; } = string.Empty;
        public string PassportValue { get; set; } = string.Empty;
        public string DocumentValue { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public int Severity { get; set; } // 1: Low, 2: Medium, 3: High
    }

    public interface IComparisonService
    {
        Task<ComparisonResult> CompareDocumentsAsync(int passportMasterId);
        List<DiscrepancyInfo> FindDiscrepancies(PassportMaster passport, PassengerDocument document);
    }
}
