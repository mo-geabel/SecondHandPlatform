using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;

namespace Website.Services
{
    public class S3ImageService : IImageService
    {
        private readonly string _bucketName;
        private readonly IAmazonS3 _s3Client;

        public S3ImageService(IConfiguration config)
        {
            // 1. Read settings from appsettings.json
            _bucketName = config["AWS:BucketName"] ?? throw new System.InvalidOperationException("AWS:BucketName is not configured.");
            var accessKey = config["AWS:AccessKey"];
            var secretKey = config["AWS:SecretKey"];
            var region = config["AWS:Region"];

            // 2. Create the AWS Connection
            var regionEndpoint = RegionEndpoint.GetBySystemName(region);
            _s3Client = new AmazonS3Client(accessKey, secretKey, regionEndpoint);
        }

        public async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            if (imageFile == null) return string.Empty;

            // 1. Generate unique filename
            var uniqueFileName = $"{Guid.NewGuid()}_{imageFile.FileName}";

            // 2. Create the upload request
            var request = new PutObjectRequest
            {
                InputStream = imageFile.OpenReadStream(),
                BucketName = _bucketName,
                Key = uniqueFileName,
                CannedACL = S3CannedACL.PublicRead // Make it visible to browsers
            };

            // 3. Send to AWS
            await _s3Client.PutObjectAsync(request);

            // 4. Return the Public URL (e.g., https://bucket.s3.amazonaws.com/file.jpg)
            return $"https://{_bucketName}.s3.amazonaws.com/{uniqueFileName}";
        }

        public async Task DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            // AWS URLs look like: https://bucket.s3.amazonaws.com/FILENAME.jpg
            // We need to extract just "FILENAME.jpg"
            var fileName = Path.GetFileName(new Uri(imageUrl).LocalPath);

            var request = new DeleteObjectRequest
            {
                BucketName = _bucketName,
                Key = fileName
            };

            await _s3Client.DeleteObjectAsync(request);
        }
    }
}