namespace PassportDocumentExtractor.Services
{
    public interface IGoogleVisionService
    {
        Task<Dictionary<string, string>> ExtractTextFromImageAsync(string imagePath);
        Task<Dictionary<string, string>> ExtractTextFromStreamAsync(Stream imageStream, string fileName);
    }
}
