using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeptWise.Data;
using DeptWise.Models;

namespace DeptWise.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Homepage
        public IActionResult Index()
        {
            var stats = new
            {
                TotalDepartments = _context.Departments.Count(d => d.IsActive),
                QuizzesTaken = _context.QuizResults.Count()
            };

            ViewBag.Stats = stats;
            return View();
        }

        // Browse All Departments
        public async Task<IActionResult> Departments()
        {
            var departments = await _context.Departments
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .ToListAsync();

            return View(departments);
        }

        // About Page
        public IActionResult About()
        {
            return View();
        }
    }
}