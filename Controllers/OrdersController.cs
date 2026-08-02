using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS.Models;

namespace POS.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;
        public OrdersController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult GetAllOrders()
        {
            var storeOrders = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToList();
            return View("GetAllOrders", storeOrders);
        }

        public IActionResult CreateOrder()
        {
            ViewBag.Customers = _context.Customers.ToList();
            ViewBag.Employees = _context.Employees.ToList();
            ViewBag.Products = _context.Products.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult SaveCreate(Order order)
        {
            // Filter out invalid items
            order.OrderItems = order.OrderItems.Where(oi => oi.ProductId > 0 && oi.Quantity > 0).ToList();

            decimal subtotal = 0;
            foreach (var item in order.OrderItems)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product != null)
                {
                    item.UnitPrice = product.Price;
                    subtotal += product.Price * item.Quantity;
                }
            }

            decimal tax = subtotal * 0.14m;
            order.TotalAmount = subtotal + tax;

            _context.Orders.Add(order);
            _context.SaveChanges();

            return RedirectToAction("GetAllOrders");
        }

        public IActionResult EditOrder(int id)
        {
            ViewBag.Customers = _context.Customers.ToList();
            ViewBag.Employees = _context.Employees.ToList();
            ViewBag.Products = _context.Products.ToList();

            var result = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.OrderID == id);
            return View("EditOrder", result);
        }

        [HttpPost]
        public IActionResult SaveEdit(Order order)
        {
            var existingOrder = _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.OrderID == order.OrderID);

            if (existingOrder == null)
                return NotFound();

            existingOrder.CustomerId = order.CustomerId;
            existingOrder.EmployeeID = order.EmployeeID;
            existingOrder.OrderDate = order.OrderDate;
            existingOrder.Status = order.Status;

            // Remove existing items
            _context.OrderItems.RemoveRange(existingOrder.OrderItems);

            // Filter and set new items
            var newItems = order.OrderItems.Where(oi => oi.ProductId > 0 && oi.Quantity > 0).ToList();
            decimal subtotal = 0;
            foreach (var item in newItems)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product != null)
                {
                    item.UnitPrice = product.Price;
                    item.OrderId = order.OrderID;
                    subtotal += product.Price * item.Quantity;
                    _context.OrderItems.Add(item);
                }
            }

            decimal tax = subtotal * 0.14m;
            existingOrder.TotalAmount = subtotal + tax;

            _context.Orders.Update(existingOrder);
            _context.SaveChanges();
            return RedirectToAction("GetAllOrders");
        }

        public IActionResult Remove(int id)
        {
            var result = _context.Orders.FirstOrDefault(o => o.OrderID == id);
            _context.Orders.Remove(result);
            _context.SaveChanges();
            return RedirectToAction("GetAllOrders");
        }
    }


}
