using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Website.Models;
using Website.Repositories.Interfaces;

namespace Website.Controllers;

public class HomeController(
    ICategoryRepository categoryRepository,
    IProductRepository productRepository) : Controller
{
    private readonly ICategoryRepository _categoryRepository = categoryRepository;
    private readonly IProductRepository _productRepository = productRepository;

    public async Task<IActionResult> Index()
    {
        // Featured categories for homepage
        ViewBag.FeaturedCategories = await _categoryRepository.GetAllCategoriesAsync(); 

        // Recent products (12 newest that are not sold)
        ViewBag.RecentProducts = await _productRepository.GetRecentProducts(12);

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
