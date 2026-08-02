using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using POS.Models;

namespace POS.Controllers
{
    public class CustomersController : Controller
    {
        private readonly AppDbContext _context;
        
        public CustomersController (AppDbContext context)
        {
            _context = context;
        }
        public IActionResult GetAllCustomers()
        {
            var mycustomers = _context.Customers.ToList();
            return View(mycustomers); 
        }
        public IActionResult Create()
        {
            return View("Create");
        }

        [HttpPost]
        public IActionResult SaveCreate(Customer customer)
        {
            var Result = _context.Customers.Add(customer);
            _context.SaveChanges();
            return RedirectToAction("GetAllCustomers");
        }
        public IActionResult Edit(int Id)
        {
            var customer = _context.Customers.FirstOrDefault(s => s.Id == Id);
            return View("Edit", customer);
        }
        public IActionResult SaveEdit(Customer customer)
        {
            var Result = _context.Customers.Update(customer);
            _context.SaveChanges();
            return RedirectToAction("GetAllCustomers");
        }
        public IActionResult Remove(int Id )
        {
            var Result = _context.Customers.FirstOrDefault(s =>s.Id == Id);
            if (Result != null)
            _context.Customers.Remove(Result);
            _context.SaveChanges();
            return RedirectToAction("GetAllCustomers");
        }

    }
}
