using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_CRUD_Core.DBContext;
using MVC_CRUD_Core.Models;

namespace MVC_CRUD_Core.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDBContext _context;

        public EmployeeController(AppDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> EmployeeView()
        {
            var employees = await _context.Employees
                 .Include(e => e.Department)
                 .ToListAsync();

            return View(employees);
        }
        
        [HttpGet]
        public IActionResult EmployeeCreate()
        {
            ViewBag.Departments = _context.Department.ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> EmployeeCreate(Employee emp)
        {
            if (!ModelState.IsValid)
                return View(emp);
           
            var employee = _context.Employees.Where(x => x.Name.Trim().ToLower() == emp.Name.ToLower().Trim()).FirstOrDefault();
            if (employee != null)
            {
                ModelState.AddModelError("Name", "An employee with this name already exists.");
                return View(emp);
            }
            else
            {
                await _context.Employees.AddAsync(emp);
                await _context.SaveChangesAsync();
                return RedirectToAction("EmployeeView");
            }
        }
    }
}
