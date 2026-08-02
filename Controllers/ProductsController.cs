using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS.Models;
using System.IO;
using Microsoft.AspNetCore.Hosting;

public class ProductsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public ProductsController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    public IActionResult Index(string search)
    {
        var result = _context.Products.Include(p => p.Category).Include(p => p.Supplier).AsQueryable();
        if (!string.IsNullOrEmpty(search))
        {
            var searchValue = search.ToLower();
            result = result.Where(p =>
                p.Name.ToLower().Contains(searchValue));
        }

        return View(result.ToList());
    }

    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories.ToList();
        ViewBag.Suppliers = _context.Suppliers.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (ModelState.IsValid)
        {
            if (product.ImageFile != null && product.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                Directory.CreateDirectory(uploadsFolder);
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(product.ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    product.ImageFile.CopyTo(fileStream);
                }
                product.ImagePath = "/images/products/" + uniqueFileName;
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        ViewBag.Categories = _context.Categories.ToList();
        ViewBag.Suppliers = _context.Suppliers.ToList();
        return View(product);
    }

    public IActionResult Edit(int id)
    {
        var product = _context.Products.FirstOrDefault(p =>
            p.ProductID == id);

        if (product == null)
            return NotFound();

        ViewBag.Categories = _context.Categories.ToList();
        ViewBag.Suppliers = _context.Suppliers.ToList();
        return View(product);
    }

    [HttpPost]
    public IActionResult Edit(Product product)
    {
        var existingProduct = _context.Products.FirstOrDefault(p =>
            p.ProductID == product.ProductID);

        if (existingProduct == null)
            return NotFound();

        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;
        existingProduct.CategoryId = product.CategoryId;
        existingProduct.SupplierID = product.SupplierID;
        existingProduct.StockQuantity = product.StockQuantity;

        if (product.ImageFile != null && product.ImageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder);
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(product.ImageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                product.ImageFile.CopyTo(fileStream);
            }
            existingProduct.ImagePath = "/images/products/" + uniqueFileName;
        }

        _context.Products.Update(existingProduct);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var product = _context.Products.FirstOrDefault(p =>
            p.ProductID == id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}