namespace ParkingAPI.Models
{
    public class ImageStorage
    {
        private readonly IWebHostEnvironment _env;
        public ImageStorage(IWebHostEnvironment env) => env = env;

        public async Task<string> SaveAsync(byte[] data, string contentType)
        {
            var ext = contentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/gif" => ".gif",
                "image/webp" => ".webp",
                _ => throw new InvalidOperationException($"Ikke tilladt type: {contentType}")
            };

            var folder = Path.Combine(_env.WebRootPath, "images", "entries");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{ext}";
            await File.WriteAllBytesAsync(Path.Combine(folder, fileName), data);

            return $"/images/entries/{fileName}"; // URL-sti
        }
    }
}