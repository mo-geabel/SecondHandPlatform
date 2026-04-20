using Microsoft.EntityFrameworkCore;
using Website.Data;
using Website.Models;
using Website.Repositories.Interfaces;

namespace Website.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        // Dependency Injection: We ask for the Database Context here
        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Product>> GetRecentProducts(int count)
        {
            return await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Tags)
                .Where(p => !p.IsSold)
                .OrderByDescending(p => p.CreatedDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            // Include Category so we can show the category name
            // Include User so we can show who is selling it
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.User) 
                .Include(p => p.Images)
                .Include(p => p.Tags)
                .ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.User)
                .Include(p => p.Images)
                .Include(p=>p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetProductsByUserIdAsync(string userId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Tags)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await SaveAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            await SaveAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await SaveAsync();
            }
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm, int? categoryId)
            {
                // Start with "All Products"
                var query = _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.User)
                    .Include(p => p.Tags)
                    .AsQueryable(); // Allows us to add "Where" clauses dynamically

                // 1. Filter by Category (if user selected one)
                if (categoryId.HasValue)
                {
                    query = query.Where(p => p.CategoryId == categoryId.Value);
                }

                // 2. Filter by Search Text (if user typed something)
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    // Search inside Title OR Description
                    query = query.Where(p => p.Title.Contains(searchTerm) || p.Description.Contains(searchTerm));
                }

                return await query.ToListAsync();
            }

            public async Task<ProductImage?> GetProductImageByIdAsync(int imageId)
                {
                    return await _context.ProductImages.FindAsync(imageId);
                }

            public async Task DeleteProductImageAsync(ProductImage image)
            {
                if (image == null) return;
                _context.ProductImages.Remove(image);
                // Note: We don't call SaveAsync() here. 
                // The Controller will call UpdateProductAsync, which saves everything at once.
            }

            public async Task<IEnumerable<Product>> GetProductsByBuyerIdAsync(string buyerId)
            {
                return await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.User)             // Include Seller info so we see who we bought from
                    .Include(p => p.Images)
                    .Include(p => p.Tags)
                    .Where(p => p.BuyerId == buyerId) // Filter by Buyer
                    .ToListAsync();
            }

            // ... inside ProductRepository class ...

        public async Task<IEnumerable<Tag>> GetAllTagsAsync()
        {
            return await _context.Tags.ToListAsync();
        }

        public async Task<List<Tag>> GetTagsByIdsAsync(List<int> ids)
        {
            return await _context.Tags.Where(t => ids.Contains(t.Id)).ToListAsync();
        }
    }
}