using PassportDocumentExtractor.Data;
using PassportDocumentExtractor.Models;
using System.Text.Json;

namespace PassportDocumentExtractor.Services
{
    public class DocumentExtractionService : IDocumentExtractionService
    {
        private readonly IGoogleVisionService _googleVisionService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DocumentExtractionService> _logger;
        private readonly IWebHostEnvironment _environment;

        public DocumentExtractionService(
            IGoogleVisionService googleVisionService,
            ApplicationDbContext context,
            ILogger<DocumentExtractionService> logger,
            IWebHostEnvironment environment)
        {
            _googleVisionService = googleVisionService;
            _context = context;
            _logger = logger;
            _environment = environment;
        }

        public async Task<PassportMaster?> ExtractPassportDetailsAsync(IFormFile passportImage, string projectName)
        {
            try
            {
                if (passportImage == null || passportImage.Length == 0)
                    return null;

                // Save uploaded image
                var fileName = $"{Guid.NewGuid()}_{passportImage.FileName}";
                var filePath = Path.Combine(_environment.WebRootPath, "uploads", "passports", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                using (var stream = System.IO.File.Create(filePath))
                {
                    await passportImage.CopyToAsync(stream);
                }

                // Extract text using Google Vision
                var extractedData = await _googleVisionService.ExtractTextFromStreamAsync(
                    passportImage.OpenReadStream(), passportImage.FileName);

                // Create PassportMaster record
                var passport = new PassportMaster
                {
                    ProjectName = projectName,
                    PassportNumber = extractedData.GetValueOrDefault("PassportNumber", ""),
                    FirstName = extractedData.GetValueOrDefault("FirstName", ""),
                    LastName = extractedData.GetValueOrDefault("LastName", ""),
                    FatherName = extractedData.GetValueOrDefault("FatherName"),
                    MotherName = extractedData.GetValueOrDefault("MotherName"),
                    SpouseName = extractedData.GetValueOrDefault("SpouseName"),
                    Address = extractedData.GetValueOrDefault("Address", ""),
                    Nationality = extractedData.GetValueOrDefault("Nationality", ""),
                    Gender = extractedData.GetValueOrDefault("Gender", ""),
                    PassportImagePath = Path.Combine("uploads", "passports", fileName),
                    OcrJsonData = JsonSerializer.Serialize(extractedData)
                };

                _context.PassportMasters.Add(passport);
                await _context.SaveChangesAsync();

                return passport;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error extracting passport details: {ex.Message}");
                throw;
            }
        }

        public async Task<PassengerDocument?> ExtractPassengerDetailsAsync(IFormFile documentImage, string documentType, int passportMasterId)
        {
            try
            {
                if (documentImage == null || documentImage.Length == 0)
                    return null;

                // Save uploaded image
                var fileName = $"{Guid.NewGuid()}_{documentImage.FileName}";
                var dirName = documentType.ToLower().Replace(" ", "");
                var filePath = Path.Combine(_environment.WebRootPath, "uploads", dirName, fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                using (var stream = System.IO.File.Create(filePath))
                {
                    await documentImage.CopyToAsync(stream);
                }

                // Extract text using Google Vision
                var extractedData = await _googleVisionService.ExtractTextFromStreamAsync(
                    documentImage.OpenReadStream(), documentImage.FileName);

                // Create PassengerDocument record
                var document = new PassengerDocument
                {
                    PassportMasterId = passportMasterId,
                    DocumentType = documentType,
                    DocumentName = documentImage.FileName,
                    FirstName = extractedData.GetValueOrDefault("FirstName"),
                    LastName = extractedData.GetValueOrDefault("LastName"),
                    DocumentNumber = extractedData.GetValueOrDefault("DocumentNumber"),
                    DocumentImagePath = Path.Combine("uploads", dirName, fileName),
                    ExtractedData = JsonSerializer.Serialize(extractedData)
                };

                _context.PassengerDocuments.Add(document);
                await _context.SaveChangesAsync();

                return document;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error extracting passenger details: {ex.Message}");
                throw;
            }
        }

        public async Task UpdatePassportDetailsAsync(PassportMaster passport)
        {
            try
            {
                passport.UpdatedDate = DateTime.UtcNow;
                _context.PassportMasters.Update(passport);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating passport details: {ex.Message}");
                throw;
            }
        }
    }
}
