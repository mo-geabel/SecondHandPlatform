using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Website.Models;
using Website.Repositories.Interfaces;

namespace Website.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly IReportRepository _reportRepo;
        private readonly IProductRepository _productRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportController(IReportRepository reportRepo, IProductRepository productRepo, UserManager<ApplicationUser> userManager)
        {
            _reportRepo = reportRepo;
            _productRepo = productRepo;
            _userManager = userManager;
        }

        // GET: Report/Create?productId=5
        public async Task<IActionResult> Create(int productId)
        {
            var product = await _productRepo.GetProductByIdAsync(productId);
            if (product == null) return NotFound();

            // CONSTRAINT: Owner cannot report their own product
            var userId = _userManager.GetUserId(User);
            if (product.UserId == userId)
            {
                TempData["Error"] = "You cannot report your own product.";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            ViewBag.ProductName = product.Title;
            // Pass the productId to the view so we can send it back in the form
            return View(new ProductReport { ProductId = productId });
        }

        // POST: Report/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductReport report)
        {
            var userId = _userManager.GetUserId(User);
            
            // Re-check constraint on POST
            var product = await _productRepo.GetProductByIdAsync(report.ProductId);
            if (product != null && product.UserId == userId)
            {
                 return Forbid();
            }

            // We only validate Reason and Description
            // ProductId came from hidden field, ReporterId comes from User
            if (ModelState.IsValid)
            {
                report.ReporterId = userId;
                report.CreatedDate = DateTime.Now;
                report.IsResolved = false;

                await _reportRepo.AddReportAsync(report);
                TempData["Success"] = "Report submitted successfully.";
                return RedirectToAction("Details", "Product", new { id = report.ProductId });
            }
            return View(report);
        }

        // GET: Report/MyReports
        public async Task<IActionResult> MyReports()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Forbid();
            var reports = await _reportRepo.GetReportsByUserIdAsync(userId);
            return View(reports);
        }
    }
}