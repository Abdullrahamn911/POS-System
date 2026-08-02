using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS.Models;

namespace POS.Controllers;

public class CategoryController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetAllCategories(CancellationToken cancellationToken)
    {
        var categories = await context.Categories
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return View("GetAllCategories", categories);
    }

    [HttpGet]
    public IActionResult NavigateToCreateCategory()
    {
        return View("CreateCategory");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCategory(Category category, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("CreateCategory", category);
        }

        context.Categories.Add(category);
        await context.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(GetAllCategories));
    }

    [HttpGet]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken cancellationToken)
    {
        var categoryToRemove = await context.Categories
            .FirstOrDefaultAsync(category => category.Id == id, cancellationToken);

        if (categoryToRemove is null)
        {
            return NotFound();
        }

        context.Categories.Remove(categoryToRemove);
        await context.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(GetAllCategories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(Category category, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("UpdateCategory", category);
        }

        context.Categories.Update(category);
        await context.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(GetAllCategories));
    }

    [HttpGet]
    public async Task<IActionResult> NavigateToUpdateCategory(int id, CancellationToken cancellationToken)
    {
        var categoryToUpdate = await context.Categories
            .FirstOrDefaultAsync(category => category.Id == id, cancellationToken);

        if (categoryToUpdate is null)
        {
            return NotFound();
        }

        return View("UpdateCategory", categoryToUpdate);
    }
}