using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeptWise.Data;
using DeptWise.ViewModels;

namespace DeptWise.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Department Details
        public async Task<IActionResult> Details(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            var marketData = await _context.MarketData
                .Where(m => m.DepartmentId == id)
                .OrderByDescending(m => m.Year)
                .FirstOrDefaultAsync();

            var similar = await _context.Departments
                .Where(d => d.IsActive && d.DepartmentId != id)
                .Take(3)
                .ToListAsync();

            var viewModel = new DepartmentDetailsViewModel
            {
                Department = department,
                LatestMarketData = marketData,
                SimilarDepartments = similar
            };

            return View(viewModel);
        }

        // Compare Two Departments
        public async Task<IActionResult> Compare(int id1, int id2)
        {
            var dept1 = await _context.Departments.FindAsync(id1);
            var dept2 = await _context.Departments.FindAsync(id2);

            if (dept1 == null || dept2 == null)
            {
                return NotFound();
            }

            var market1 = await _context.MarketData
                .Where(m => m.DepartmentId == id1)
                .OrderByDescending(m => m.Year)
                .FirstOrDefaultAsync();

            var market2 = await _context.MarketData
                .Where(m => m.DepartmentId == id2)
                .OrderByDescending(m => m.Year)
                .FirstOrDefaultAsync();

            var viewModel = new CompareDepartmentsViewModel
            {
                Department1 = dept1,
                Department2 = dept2,
                Market1 = market1,
                Market2 = market2
            };

            return View(viewModel);
        }
    }
}