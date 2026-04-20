using Microsoft.EntityFrameworkCore;
using Website.Data;
using Website.Models;
using Website.Repositories.Interfaces;

namespace Website.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task AddCategoryAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await SaveAsync();
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            _context.Categories.Update(category);
            await SaveAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await SaveAsync();
            }
        }

        public async Task<bool> HasProductsAsync(int categoryId)
            {
                return await _context.Products.AnyAsync(p => p.CategoryId == categoryId);
            }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}