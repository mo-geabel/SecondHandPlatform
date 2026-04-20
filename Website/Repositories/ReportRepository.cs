using Microsoft.EntityFrameworkCore;
using Website.Data;
using Website.Models;
using Website.Repositories.Interfaces;

namespace Website.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ApplicationDbContext _context;

        public ReportRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddReportAsync(ProductReport report)
        {
            await _context.ProductReports.AddAsync(report);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProductReport>> GetReportsByUserIdAsync(string userId)
        {
            return await _context.ProductReports
                .Include(r => r.Product)
                .ThenInclude(p => p!.Images)
                .Where(r => r.ReporterId == userId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductReport>> GetAllReportsAsync()
        {
            return await _context.ProductReports
                .Include(r => r.Product)
                .Include(r => r.Reporter)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task<ProductReport?> GetReportByIdAsync(int id)
        {
            return await _context.ProductReports.FindAsync(id);
        }

        public async Task UpdateReportAsync(ProductReport report)
        {
            _context.ProductReports.Update(report);
            await _context.SaveChangesAsync();
        }
    }
}