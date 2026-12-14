using SkiaSharp;

namespace GymWebApp.Services
{
    public class ImageService
    {
        private const long MaxFileSize = 12 * 1024 * 1024; // 12 MB
        private const int MaxSize = 800;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IWebHostEnvironment _env;

        public ImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        // null = fișier valid, altfel mesajul de eroare
        public string? Validate(IFormFile file)
        {
            if (file.Length == 0)
                return "The file is empty.";

            if (file.Length > MaxFileSize)
                return "The image must be smaller than 12 MB.";

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return "Only .jpg, .jpeg, .png and .webp files are allowed.";

            return null;
        }

        // întoarce calea pozei salvate sau null dacă fișierul nu e o imagine reală
        public async Task<string?> SaveAsync(IFormFile file, string folder)
        {
            using var memory = new MemoryStream();
            await file.CopyToAsync(memory);
            memory.Position = 0;

            using var original = SKBitmap.Decode(memory);
            if (original == null)
                return null;

            var scale = Math.Min(1.0, (double)MaxSize / Math.Max(original.Width, original.Height));
            var info = new SKImageInfo((int)(original.Width * scale), (int)(original.Height * scale));

            using var resized = original.Resize(info, new SKSamplingOptions(SKCubicResampler.Mitchell));
            using var image = SKImage.FromBitmap(resized);
            using var data = image.Encode(SKEncodedImageFormat.Webp, 80);

            var fileName = $"{Guid.NewGuid()}.webp";
            var directory = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(directory);

            await using var output = File.Create(Path.Combine(directory, fileName));
            data.SaveTo(output);

            return $"/uploads/{folder}/{fileName}";
        }

        public void Delete(string? path)
        {
            if (string.IsNullOrEmpty(path))
                return;

            var fullPath = Path.Combine(_env.WebRootPath, path.TrimStart('/'));
            
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
    }
}