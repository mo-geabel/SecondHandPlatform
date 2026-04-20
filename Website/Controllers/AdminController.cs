using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Website.Data;
using Website.Models;
using Website.Repositories.Interfaces;
using Website.Services;

namespace Website.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IProductRepository _productRepo;
        private readonly IImageService _imageService;
        private readonly IReportRepository _reportRepo; // <--- This was the new addition


        public AdminController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager,
            IProductRepository productRepo,
            IImageService imageService,
            IReportRepository reportRepo) // <--- This was the new addition
        {
            _context = context;
            _userManager = userManager;
            _productRepo = productRepo;
            _imageService = imageService;
            _reportRepo = reportRepo; // <--- This was the new addition
        }

        // GET: Admin/Cargo (Existing)
        public async Task<IActionResult> Cargo()
        {
            var orders = await _context.Products
                .Include(p => p.User)
                .Include(p => p.Buyer)
                .Where(p => p.IsSold && p.OrderStatus != "Delivered")
                .ToListAsync();

            return View(orders);
        }

        // POST: Admin/UpdateCargo (Existing)
        [HttpPost]
        public async Task<IActionResult> UpdateCargo(int productId, string status)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                product.OrderStatus = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Cargo));
        }

        // --- NEW: User Management ---

        // GET: Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        // POST: Admin/DeleteUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Prevent deleting yourself (The logged in Admin)
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "You cannot delete your own Admin account!";
                return RedirectToAction(nameof(Users));
            }

            // 1. Get all products owned by this user
            var userProducts = await _productRepo.GetProductsByUserIdAsync(id);

            // 2. Loop through and delete them (and their images)
            foreach (var product in userProducts)
            {
                // Delete images from disk/cloud
                if (product.Images != null)
                {
                    foreach (var img in product.Images)
                    {
                        if (!string.IsNullOrEmpty(img.ImageUrl))
                        {
                            await _imageService.DeleteImageAsync(img.ImageUrl);
                        }
                    }
                }
                
                // Delete product from DB
                await _productRepo.DeleteProductAsync(product.Id);
            }

            // 3. Delete the User Account
            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "User and all their products have been deleted.";
            }
            else
            {
                TempData["Error"] = "Error deleting user.";
            }

            return RedirectToAction(nameof(Users));
        }

            // GET: Admin/Reports
        public async Task<IActionResult> Reports()
        {
            // This fetches the list for the dashboard
            var reports = await _reportRepo.GetAllReportsAsync();
            if (reports == null)
            {
                return NotFound();
            }
            return View(reports);
        }

        // POST: Admin/ReplyReport
        [HttpPost]
        public async Task<IActionResult> ReplyReport(int id, string reply)
        {
            var report = await _reportRepo.GetReportByIdAsync(id);
            if (report != null)
            {
                report.AdminReply = reply;
                report.IsResolved = true; // Mark as resolved
                await _reportRepo.UpdateReportAsync(report);
            }
            return RedirectToAction(nameof(Reports));
        }
    }
}