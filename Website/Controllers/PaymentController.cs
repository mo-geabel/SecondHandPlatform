using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Website.Models;
using Website.Repositories.Interfaces;
using Website.ViewModels;

namespace Website.Controllers
{
    [Authorize] // Must be logged in to buy!
    public class PaymentController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public PaymentController(IProductRepository productRepo, UserManager<ApplicationUser> userManager)
        {
            _productRepo = productRepo;
            _userManager = userManager;
        }

        // GET: Payment/Checkout/5
        public async Task<IActionResult> Checkout(int id)
        {
            var product = await _productRepo.GetProductByIdAsync(id);
            
            if (product == null) return NotFound();
            if (product.IsSold) return RedirectToAction("Index", "Product"); // Can't buy sold items

            // Don't let seller buy their own item
            var userId = _userManager.GetUserId(User);
            if (product.UserId == userId) 
            {
                TempData["Error"] = "You cannot buy your own product!";
                return RedirectToAction("Details", "Product", new { id = product.Id });
            }

            // Prepare the view model
            var model = new PaymentViewModel
            {
                ProductId = product.Id,
                ProductName = product.Title,
                Price = product.Price,
                // Use first image if available
                ImageUrl = product.Images?.FirstOrDefault()?.ImageUrl 
            };

            return View(model);
        }

        // POST: Payment/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Checkout(PaymentViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var product = await _productRepo.GetProductByIdAsync(model.ProductId);
            if (product == null || product.IsSold) return NotFound();

            // Simulate Payment Delay
            await Task.Delay(1500); 

            // --- CHANGED LOGIC ---
            product.IsSold = true;
            product.BuyerId = _userManager.GetUserId(User);
            
            // 1. Set Status to "Processing" (Money is held in middle)
            product.OrderStatus = "Processing"; 

            // Note: We DO NOT add money to the seller yet!
            
            await _productRepo.UpdateProductAsync(product);

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}