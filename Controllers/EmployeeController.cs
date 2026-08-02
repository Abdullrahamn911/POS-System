using Microsoft.AspNetCore.Mvc;
using POS.Models;
using System.Linq;

namespace POS.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // Display All Employees
        public IActionResult GetAllEmployees()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        // Navigate to Create Employee Page
        public IActionResult NavigateToCreateEmployee()
        {
            return View("CreateEmployee");
        }

        // Add Employee
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();

                return RedirectToAction("GetAllEmployees");
            }

            return View("CreateEmployee", employee);
        }

        // Delete Employee
        public IActionResult DeleteEmployee(int id)
        {
            var employeeToRemove = _context.Employees.FirstOrDefault(e => e.EmployeeID == id);

            if (employeeToRemove != null)
            {
                _context.Employees.Remove(employeeToRemove);
                _context.SaveChanges();
            }

            return RedirectToAction("GetAllEmployees");
        }

        // Navigate to Update Employee Page
        public IActionResult NavigateToUpdateEmployee(int id)
        {
            var employeeToUpdate = _context.Employees.FirstOrDefault(e => e.EmployeeID == id);

            if (employeeToUpdate == null)
            {
                return NotFound();
            }

            return View("UpdateEmployee", employeeToUpdate);
        }

        // Update Employee
        [HttpPost]
        public IActionResult UpdateEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();

                return RedirectToAction("GetAllEmployees");
            }

            return View(employee);
        }
    }
}