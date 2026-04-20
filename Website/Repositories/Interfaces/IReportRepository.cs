using Website.Models;

namespace Website.Repositories.Interfaces
{
    public interface IReportRepository
    {
        Task AddReportAsync(ProductReport report);
        Task<IEnumerable<ProductReport>> GetReportsByUserIdAsync(string userId); // For users to see their history
        Task<IEnumerable<ProductReport>> GetAllReportsAsync(); // For Admins
        Task<ProductReport?> GetReportByIdAsync(int id);
        Task UpdateReportAsync(ProductReport report); // For Admin replies
    }
}