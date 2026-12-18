using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers;

public class ProductsController : Controller
{
    private static readonly List<Product> Products =
    [
        new() { Id = 1, Name = "Laptop", Price = 28000, Category = "Electronics", Description = "Lightweight laptop for coding and daily work." },
        new() { Id = 2, Name = "Headphones", Price = 1500, Category = "Audio", Description = "Over-ear headphones with clear sound." },
        new() { Id = 3, Name = "Mechanical Keyboard", Price = 2200, Category = "Electronics", Description = "Tactile compact keyboard for developers." },
        new() { Id = 4, Name = "Desk Lamp", Price = 650, Category = "Home", Description = "Adjustable LED lamp for desk setups." },
        new() { Id = 5, Name = "Coffee Mug", Price = 250, Category = "Kitchen", Description = "Ceramic mug that keeps drinks warm." }
    ];

    public IActionResult Index(string? search, string? category)
    {
        IEnumerable<Product> query = Products;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Categories = Products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();

        return View(query.ToList());
    }

    public IActionResult Details(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }
}