using PassportDocumentExtractor.Models;

namespace PassportDocumentExtractor.Services
{
    public interface IDocumentExtractionService
    {
        Task<PassportMaster?> ExtractPassportDetailsAsync(IFormFile passportImage, string projectName);
        Task<PassengerDocument?> ExtractPassengerDetailsAsync(IFormFile documentImage, string documentType, int passportMasterId);
        Task UpdatePassportDetailsAsync(PassportMaster passport);
    }
}
