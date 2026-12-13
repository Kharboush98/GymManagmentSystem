using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = [".jpeg", ".jpg", ".png"];
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger , IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public bool Delete(string fileName, string folderName)
        {
            throw new NotImplementedException();
        }

        public (Stream FileStream, string ContentType)? GetFile(string fileName, string folderName)
        {
            throw new NotImplementedException();
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead || fileStream.Length == 0)
                return null;

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"Rejected Upload: File size is too large ({fileStream.Length} bytes)");
                return null;
            }

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if(string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"Rejected Upload: Extension {extension} not allowed");
                return null;
            }

            var folderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(folderPath);

            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, storedFileName);

            try
            {
                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to Upload File {fileName}");
                return null;
            }
        }

        private string GetFolderPath(string folderName)
        {
            return Path.Combine(_env.ContentRootPath, folderName);
        }
    }
}
