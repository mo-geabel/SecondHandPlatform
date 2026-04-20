namespace Website.Services
{
   public interface IImageService
{
    Task<string> SaveImageAsync(IFormFile imageFile);
    Task DeleteImageAsync(string imageUrl); // <--- ADD METHOD TO DELETE IMAGE
}
}