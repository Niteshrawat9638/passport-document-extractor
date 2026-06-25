using Google.Cloud.Vision.V1;
using System.Text.Json;

namespace PassportDocumentExtractor.Services
{
    public class GoogleVisionService : IGoogleVisionService
    {
        private readonly ILogger<GoogleVisionService> _logger;
        private readonly IConfiguration _configuration;

        public GoogleVisionService(ILogger<GoogleVisionService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<Dictionary<string, string>> ExtractTextFromImageAsync(string imagePath)
        {
            try
            {
                var client = ImageAnnotatorClient.Create();
                var image = Image.FromFile(imagePath);
                var request = new BatchAnnotateImagesRequest
                {
                    Requests =
                    {
                        new AnnotateImageRequest
                        {
                            Image = image,
                            Features =
                            {
                                new Feature { Type = Feature.Types.Type.TextDetection },
                                new Feature { Type = Feature.Types.Type.DocumentTextDetection }
                            }
                        }
                    }
                };

                var response = await client.BatchAnnotateImagesAsync(request);
                return ExtractPassportData(response.Responses[0]);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error extracting text from image: {ex.Message}");
                throw;
            }
        }

        public async Task<Dictionary<string, string>> ExtractTextFromStreamAsync(Stream imageStream, string fileName)
        {
            try
            {
                var client = ImageAnnotatorClient.Create();
                var image = Image.FromStream(imageStream);
                var request = new BatchAnnotateImagesRequest
                {
                    Requests =
                    {
                        new AnnotateImageRequest
                        {
                            Image = image,
                            Features =
                            {
                                new Feature { Type = Feature.Types.Type.TextDetection },
                                new Feature { Type = Feature.Types.Type.DocumentTextDetection }
                            }
                        }
                    }
                };

                var response = await client.BatchAnnotateImagesAsync(request);
                return ExtractPassportData(response.Responses[0]);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error extracting text from stream: {ex.Message}");
                throw;
            }
        }

        private Dictionary<string, string> ExtractPassportData(AnnotateImageResponse response)
        {
            var extractedData = new Dictionary<string, string>();

            if (response.TextAnnotations.Count > 0)
            {
                var fullText = response.TextAnnotations[0].Description;
                _logger.LogInformation($"Extracted text: {fullText}");

                // Parse text to extract passport details
                extractedData = ParsePassportText(fullText);
            }

            return extractedData;
        }

        private Dictionary<string, string> ParsePassportText(string text)
        {
            var data = new Dictionary<string, string>();
            var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            foreach (var line in lines)
            {
                // Basic parsing - can be enhanced based on passport format
                if (line.Contains("Passport", StringComparison.OrdinalIgnoreCase))
                    data["PassportNumber"] = ExtractPassportNumber(line);
                else if (line.Contains("Name", StringComparison.OrdinalIgnoreCase))
                    data["FullName"] = line.Replace("Name", "").Trim();
            }

            return data;
        }

        private string ExtractPassportNumber(string text)
        {
            // Extract passport number using regex or simple string manipulation
            var match = System.Text.RegularExpressions.Regex.Match(text, @"\b[A-Z0-9]{8,9}\b");
            return match.Success ? match.Value : string.Empty;
        }
    }
}
