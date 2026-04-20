using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Website.Models;
using Website.Repositories.Interfaces;
using Website.Services;
using Website.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Website.Controllers
{
    [Authorize] // Forces user to be logged in to see/create products!
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IImageService _imageService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductController(
            IProductRepository productRepo, 
            ICategoryRepository categoryRepo, 
            IImageService imageService,
            UserManager<ApplicationUser> userManager)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _imageService = imageService;
            _userManager = userManager;
        }

        // GET: Product/Index
        [AllowAnonymous] // Allow guests to view the marketplace
        public async Task<IActionResult> Index(string searchTerm, int? categoryId)
        {
            // 1. Load Categories for filter
            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();

            // 2. Get Products
            IEnumerable<Product> products;
            if (!string.IsNullOrEmpty(searchTerm) || categoryId.HasValue)
            {
                products = await _productRepo.SearchProductsAsync(searchTerm, categoryId);
            }
            else
            {
                products = await _productRepo.GetAllProductsAsync();
            }

            // 3. Keep search state
            ViewBag.CurrentSearch = searchTerm;
            ViewBag.CurrentCategory = categoryId;

            return View(products);
        }

        // GET: Product/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepo.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: Product/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryRepo.GetAllCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            
            // Load Tags for checkboxes
            ViewBag.Tags = await _productRepo.GetAllTagsAsync();
            
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            // VALIDATION: Check max 5 images
            if (model.ImageUploads != null && model.ImageUploads.Count > 5)
            {
                ModelState.AddModelError("ImageUploads", "You can only upload a maximum of 5 images.");
            }

            // VALIDATION: Require at least 1 image
            if (model.ImageUploads == null || model.ImageUploads.Count == 0)
            {
                 ModelState.AddModelError("ImageUploads", "Please upload at least one image.");
            }

            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);

                var product = new Product
                {
                    Title = model.Title,
                    Description = model.Description,
                    Price = model.Price,
                    CategoryId = model.CategoryId,
                    CreatedDate = DateTime.Now,
                    IsSold = false,
                    UserId = userId
                };

                // NEW: Handle Tags
                if (model.SelectedTagIds != null && model.SelectedTagIds.Any())
                {
                    // Fetch the actual Tag objects from DB using the IDs
                    var selectedTags = await _productRepo.GetTagsByIdsAsync(model.SelectedTagIds);
                    
                    // Add them to the Product's list
                    // EF Core will automatically create the rows in the "ProductTag" middle table
                    foreach (var tag in selectedTags)
                    {
                        product.Tags.Add(tag);
                    }
                }

                // --- LOOP THROUGH FILES AND SAVE ---
                if (model.ImageUploads != null)
                {
                    foreach (var file in model.ImageUploads)
                    {
                        string path = await _imageService.SaveImageAsync(file);
                        var img = new ProductImage { ImageUrl = path };
                        product.Images.Add(img);
                    }
                }

                await _productRepo.AddProductAsync(product);
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepo.GetAllCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            ViewBag.Tags = await _productRepo.GetAllTagsAsync();
            return View(model);
        }

        // GET: Product/MyProducts
        public async Task<IActionResult> MyProducts()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var myProducts = await _productRepo.GetProductsByUserIdAsync(userId);
            return View(myProducts);
        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepo.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (product.UserId != userId) return Forbid();

            var viewModel = new ProductViewModel
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                // Map existing images to ViewModel list
                CurrentImages = product.Images.ToList(),
                // Map existing tags
                SelectedTagIds = product.Tags.Select(t => t.Id).ToList()
            };

            ViewBag.Categories = new SelectList(await _categoryRepo.GetAllCategoriesAsync(), "Id", "Name", product.CategoryId);
            ViewBag.Tags = await _productRepo.GetAllTagsAsync();
            return View(viewModel);
        }

// POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, ProductViewModel model)
        {
            if (id != model.Id) return NotFound();

            // 1. Fetch the original product from the database
            // We need to get the existing data (including images) to check ownership
            var existingProduct = await _productRepo.GetProductByIdAsync(id);
            
            if (existingProduct == null) return NotFound();

            // 2. Security Check: Ensure the user owns this product
            var userId = _userManager.GetUserId(User);
            if (existingProduct.UserId != userId) return Forbid();

            if (ModelState.IsValid)
            {
                // --- 3. DELETE SELECTED IMAGES ---
                if (model.ImagesToDelete != null && model.ImagesToDelete.Count > 0)
                {
                    foreach (var imageId in model.ImagesToDelete)
                    {
                        // Find the specific image in the database
                        var imageToDelete = await _productRepo.GetProductImageByIdAsync(imageId);
                        
                        // Double check: Ensure this image actually belongs to this product!
                        // (Prevents hackers from deleting other people's images by changing IDs)
                        if (imageToDelete != null && imageToDelete.ProductId == existingProduct.Id) 
                        {
                            // A. Delete physical file from wwwroot (only if a URL exists)
                            if (!string.IsNullOrEmpty(imageToDelete.ImageUrl))
                            {
                                await _imageService.DeleteImageAsync(imageToDelete.ImageUrl);
                            }
                            
                            // B. Delete record from database context
                            await _productRepo.DeleteProductImageAsync(imageToDelete); 
                        }
                    }
                }

                // --- 4. ADD NEW IMAGES (If uploaded) ---
                if (model.ImageUploads != null)
                {
                    foreach (var file in model.ImageUploads)
                    {
                        // Save to wwwroot
                        string path = await _imageService.SaveImageAsync(file);
                        
                        // Create new database entry
                        var newImg = new ProductImage 
                        { 
                            ImageUrl = path,
                            ProductId = existingProduct.Id // Link to this product
                        };
                        
                        // Add to the tracked entity
                        existingProduct.Images.Add(newImg);
                    }
                }

                // --- 5. UPDATE TEXT FIELDS ---
                existingProduct.Title = model.Title;
                existingProduct.Description = model.Description;
                existingProduct.Price = model.Price;
                existingProduct.CategoryId = model.CategoryId;

                // --- 5B. UPDATE TAGS ---
                existingProduct.Tags.Clear(); // Remove old tags
                if (model.SelectedTagIds != null && model.SelectedTagIds.Any())
                {
                    var selectedTags = await _productRepo.GetTagsByIdsAsync(model.SelectedTagIds);
                    foreach (var tag in selectedTags)
                    {
                        existingProduct.Tags.Add(tag);
                    }
                }

                // --- 6. SAVE EVERYTHING ---
                await _productRepo.UpdateProductAsync(existingProduct); 
                
                return RedirectToAction(nameof(MyProducts));
            }

            // If something failed (validation error), reload the form data
            ViewBag.Categories = new SelectList(await _categoryRepo.GetAllCategoriesAsync(), "Id", "Name", model.CategoryId);
            ViewBag.Tags = await _productRepo.GetAllTagsAsync();
            // Reload the existing images so they don't disappear from the view
            model.CurrentImages = existingProduct.Images.ToList(); 
            
            return View(model);
        }
        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepo.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            var userId = _userManager.GetUserId(User);

            // ALLOW: Owner OR Admin
            if (product.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productRepo.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (product.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            // --- DELETE IMAGE FILES FROM DISK ---
            if (product.Images != null)
            {
                foreach (var img in product.Images)
                {
                    if (!string.IsNullOrEmpty(img?.ImageUrl))
                    {
                        await _imageService.DeleteImageAsync(img.ImageUrl);
                    }
                }
            }

            await _productRepo.DeleteProductAsync(id);

            if (User.IsInRole("Admin"))
            {
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(MyProducts));
        }
        // GET: Product/MyPurchases
        [Authorize]
        public async Task<IActionResult> MyPurchases()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var purchases = await _productRepo.GetProductsByBuyerIdAsync(userId);
            return View(purchases);
        }

        // POST: Product/ConfirmReceipt
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ConfirmReceipt(int id)
        {
            var product = await _productRepo.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            // Security: Only the Buyer can confirm!
            var userId = _userManager.GetUserId(User);
            if (product.BuyerId != userId) return Forbid();

            if (product.OrderStatus == "Shipped")
            {
                // 1. Update Status
                product.OrderStatus = "Delivered";

                decimal commissionRate = 0.08m; // 0.8%
                decimal adminFee = product.Price * commissionRate;
                decimal sellerEarnings = product.Price - adminFee;

                // 2. FIND SELLER and PAY THEM
                // We need to use the User Manager or Context to get the seller object
                if (product.UserId == null)
                {
                    return RedirectToAction(nameof(MyPurchases));
                }
                var seller = await _userManager.FindByIdAsync(product.UserId);
                if (seller != null)
                {
                    // RELEASE THE MONEY!
                    seller.Balance += sellerEarnings;
                    await _userManager.UpdateAsync(seller);
                }

                     // C. Pay the Admin (0.8%)
                // We need to find the Admin user to give them the money.
                // We assume the first user with the "Admin" role is the system wallet.
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                var systemAdmin = admins.FirstOrDefault();
                
                if (systemAdmin != null)
                {
                    systemAdmin.Balance += adminFee;
                    await _userManager.UpdateAsync(systemAdmin);
                }
                

                await _productRepo.UpdateProductAsync(product);
            }

            return RedirectToAction(nameof(MyPurchases));
        }
    }
}