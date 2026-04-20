using Website.Models;

namespace Website.Repositories.Interfaces
{
    public interface IProductRepository
    {
        // Read
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<List<Product>> GetRecentProducts(int count);

        Task<IEnumerable<Product>> GetProductsByUserIdAsync(string userId);
        // Add this new method
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm, int? categoryId);
        // ... (existing methods)
        Task<ProductImage?> GetProductImageByIdAsync(int imageId); 
        Task DeleteProductImageAsync(ProductImage image);       

        // Create
        Task AddProductAsync(Product product);
        Task<IEnumerable<Product>> GetProductsByBuyerIdAsync(string buyerId); 
        // Update
        Task UpdateProductAsync(Product product);

        // Delete
        Task DeleteProductAsync(int id);
        
        Task<IEnumerable<Tag>> GetAllTagsAsync(); // To show checkboxes
        Task<List<Tag>> GetTagsByIdsAsync(List<int> ids); // To save selection

        // Save Changes
        Task SaveAsync();
    }
}