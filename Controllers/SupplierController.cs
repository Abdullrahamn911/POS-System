using Microsoft.AspNetCore.Mvc;
using POS.Models;

namespace POSProject.Controllers
{
    public class SupplierController : Controller
    {
        private readonly AppDbContext _context;

        public SupplierController(AppDbContext context)
        {
            _context = context;
        }

        // Display all suppliers
        public IActionResult ViewAllSuppliers()
        {
            var suppliers = _context.Suppliers.ToList();
            return View("ViewAllSuppliers", suppliers);
        }

        // Open Add page
        public IActionResult AddSupplier()
        {
            return View("AddSupplier");
        }

        // Save new supplier
        [HttpPost]
        public IActionResult SaveCreate(Supplier newsupplier)
        {
            _context.Suppliers.Add(newsupplier);
            _context.SaveChanges();

            return RedirectToAction("ViewAllSuppliers");
        }

        // Open Edit page
        public IActionResult EditSupplier(int id)
        {
            var supplier = _context.Suppliers.FirstOrDefault(s => s.SupplierID == id);

            if (supplier == null)
                return NotFound();

            return View("EditSupplier", supplier);
        }

        // Save Edit
        [HttpPost]
        public IActionResult SaveEdit(Supplier supplier)
        {
            _context.Suppliers.Update(supplier);
            _context.SaveChanges();

            return RedirectToAction("ViewAllSuppliers");
        }

        // Delete Supplier
        public IActionResult DeleteSupplier(int id)
        {
            var supplier = _context.Suppliers.FirstOrDefault(s => s.SupplierID == id);

            if (supplier == null)
                return NotFound();

            _context.Suppliers.Remove(supplier);
            _context.SaveChanges();

            return RedirectToAction("ViewAllSuppliers");
        }
    }
}