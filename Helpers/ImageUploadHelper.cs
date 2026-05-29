namespace TrainingCenterMVC.Helpers
{
    /// <summary>
    /// Helper class for handling image file uploads to wwwroot/uploads.
    /// </summary>
    public class ImageUploadHelper
    {
        private readonly IWebHostEnvironment _environment;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        public ImageUploadHelper(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        /// <summary>
        /// Saves an uploaded image file to wwwroot/uploads and returns the relative path.
        /// Returns null if no file was provided.
        /// </summary>
        public async Task<string?> SaveImageAsync(IFormFile? imageFile, string subFolder = "")
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            // Validate file size
            if (imageFile.Length > MaxFileSizeBytes)
                throw new InvalidOperationException("File size exceeds the 5 MB limit.");

            // Validate extension
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException($"File type '{extension}' is not allowed. Allowed types: {string.Join(", ", AllowedExtensions)}");

            // Build the upload directory
            var uploadDir = Path.Combine(_environment.WebRootPath, "uploads", subFolder);
            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            // Generate a unique filename to prevent collisions
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadDir, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            // Return relative path for storing in database
            return string.IsNullOrEmpty(subFolder)
                ? $"/uploads/{fileName}"
                : $"/uploads/{subFolder}/{fileName}";
        }

        /// <summary>
        /// Deletes an image file from the filesystem.
        /// </summary>
        public void DeleteImage(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;

            var absolutePath = Path.Combine(_environment.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(absolutePath))
                File.Delete(absolutePath);
        }
    }
}
