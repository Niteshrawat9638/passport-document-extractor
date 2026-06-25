using Microsoft.AspNetCore.Mvc;
using PassportDocumentExtractor.Data;
using PassportDocumentExtractor.Services;
using System.Text.Json;

namespace PassportDocumentExtractor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PassportController : ControllerBase
    {
        private readonly IDocumentExtractionService _extractionService;
        private readonly IComparisonService _comparisonService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PassportController> _logger;

        public PassportController(
            IDocumentExtractionService extractionService,
            IComparisonService comparisonService,
            ApplicationDbContext context,
            ILogger<PassportController> logger)
        {
            _extractionService = extractionService;
            _comparisonService = comparisonService;
            _context = context;
            _logger = logger;
        }

        [HttpPost("extract-passport")]
        public async Task<IActionResult> ExtractPassport([FromForm] IFormFile passportImage, [FromForm] string projectName)
        {
            try
            {
                var passport = await _extractionService.ExtractPassportDetailsAsync(passportImage, projectName);
                return Ok(new { success = true, data = passport });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("extract-passenger-document")]
        public async Task<IActionResult> ExtractPassengerDocument(
            [FromForm] IFormFile documentImage,
            [FromForm] string documentType,
            [FromForm] int passportMasterId)
        {
            try
            {
                var document = await _extractionService.ExtractPassengerDetailsAsync(
                    documentImage, documentType, passportMasterId);
                return Ok(new { success = true, data = document });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("passport/{id}")]
        public async Task<IActionResult> GetPassport(int id)
        {
            var passport = await _context.PassportMasters.FindAsync(id);
            if (passport == null)
                return NotFound();

            return Ok(passport);
        }

        [HttpPost("update-passport/{id}")]
        public async Task<IActionResult> UpdatePassport(int id, [FromBody] dynamic updates)
        {
            try
            {
                var passport = await _context.PassportMasters.FindAsync(id);
                if (passport == null)
                    return NotFound();

                // Update properties from JSON
                var json = updates.ToString();
                var jsonDoc = JsonDocument.Parse(json);
                foreach (var property in jsonDoc.RootElement.EnumerateObject())
                {
                    var prop = typeof(PassportDocumentExtractor.Models.PassportMaster).GetProperty(property.Name);
                    if (prop != null && prop.CanWrite)
                    {
                        var value = property.Value.GetString();
                        if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                            prop.SetValue(passport, DateTime.Parse(value ?? string.Empty));
                        else
                            prop.SetValue(passport, value);
                    }
                }

                await _extractionService.UpdatePassportDetailsAsync(passport);
                return Ok(new { success = true, data = passport });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("compare/{passportMasterId}")]
        public async Task<IActionResult> CompareDocuments(int passportMasterId)
        {
            try
            {
                var result = await _comparisonService.CompareDocumentsAsync(passportMasterId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
