namespace Website.Services
{
    public class LocalImageService : IImageService
    {
        private readonly IWebHostEnvironment _environment;

        public LocalImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            if (imageFile == null) return string.Empty;

            // 1. Generate a unique filename so images don't overwrite each other
            // "chair.jpg" becomes "chair-GUID.jpg"
            var uniqueFileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
            
            // 2. Define where to save it: wwwroot/images/products/
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "products");
            
            // Ensure the folder exists
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 3. Save the file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            // 4. Return the path for the database (e.g., "/images/products/chair-123.jpg")
            return "/images/products/" + uniqueFileName;
        }

        public async Task DeleteImageAsync(string imageUrl)
{
    if (string.IsNullOrEmpty(imageUrl)) 
        return;

    // Build the full physical path (e.g., C:/.../wwwroot/images/products/my-file.jpg)
    var imagePath = Path.Combine(_environment.WebRootPath, imageUrl.TrimStart('/'));

    if (System.IO.File.Exists(imagePath))
    {
        System.IO.File.Delete(imagePath);
    }

    await Task.CompletedTask; // We don't have a real async I/O, so we just complete the task
}
    }
}