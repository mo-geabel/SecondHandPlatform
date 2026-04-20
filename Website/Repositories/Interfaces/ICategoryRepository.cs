using System.Threading.Tasks.Dataflow;
using Amazon.Runtime.Internal.Util;
using Website.Models;

namespace Website.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id); // <--- NEW
        Task AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);  // <--- NEW
        Task DeleteCategoryAsync(int id);             // <--- NEW

        Task<bool> HasProductsAsync(int categoryId); // <--- ADD THIS
        Task SaveAsync();
    }
}