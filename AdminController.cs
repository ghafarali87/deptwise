using DeptWise.Controllers;
using DeptWise.Data;
using DeptWise.Models;
using DeptWise.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.Arm;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DeptWise.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // Check if admin is logged in
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetInt32("AdminId") != null;
        }

        // Admin Dashboard
        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var viewModel = new AdminDashboardViewModel
            {
                TotalDepartments = await _context.Departments.CountAsync(d => d.IsActive),
                TotalQuizzesTaken = await _context.QuizResults.CountAsync(),
                TotalQuestions = await _context.QuizQuestions.CountAsync(q => q.IsActive),
                RecentDepartments = await _context.Departments
                    .OrderByDescending(d => d.CreatedDate)
                    .Take(5)
                    .ToListAsync(),
                RecentResults = await _context.QuizResults
                    .Include(r => r.Department)
                    .OrderByDescending(r => r.QuizDate)
                    .Take(10)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // Manage Departments - List
        public async Task<IActionResult> Departments()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var departments = await _context.Departments
                .OrderBy(d => d.Name)
                .ToListAsync();

            return View(departments);
        }

        // Add Department - GET
        public IActionResult AddDepartment()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            return View();
        }

        // Add Department - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDepartment(DepartmentFormViewModel model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                var department = new Department
                {
                    Name = model.Name,
                    Code = model.Code,
                    Description = model.Description,
                    Degree = model.Degree,
                    Duration = model.Duration,
                    WhatYouLearn = model.WhatYouLearn,
                    JobTitles = model.JobTitles,
                    StartingSalaryMin = model.StartingSalaryMin,
                    StartingSalaryMax = model.StartingSalaryMax,
                    JobDemand = model.JobDemand,
                    DifficultyLevel = model.DifficultyLevel,
                    SkillsRequired = model.SkillsRequired,
                    IsActive = true
                };

                // Handle image upload
                if (model.Image != null && model.Image.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image.FileName);
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "departments");

                    // Create directory if not exists
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(fileStream);
                    }

                    department.ImagePath = "/images/departments/" + fileName;
                }

                _context.Departments.Add(department);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Department added successfully!";
                return RedirectToAction("Departments");
            }

            return View(model);
        }

        // Edit Department - GET
        public async Task<IActionResult> EditDepartment(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            var viewModel = new DepartmentFormViewModel
            {
                DepartmentId = department.DepartmentId,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                Degree = department.Degree,
                Duration = department.Duration,
                WhatYouLearn = department.WhatYouLearn,
                JobTitles = department.JobTitles,
                StartingSalaryMin = department.StartingSalaryMin,
                StartingSalaryMax = department.StartingSalaryMax,
                JobDemand = department.JobDemand,
                DifficultyLevel = department.DifficultyLevel,
                SkillsRequired = department.SkillsRequired
            };

            return View(viewModel);
        }

        // Edit Department - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDepartment(DepartmentFormViewModel model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                var department = await _context.Departments.FindAsync(model.DepartmentId);
                if (department == null)
                {
                    return NotFound();
                }

                department.Name = model.Name;
                department.Code = model.Code;
                department.Description = model.Description;
                department.Degree = model.Degree;
                department.Duration = model.Duration;
                department.WhatYouLearn = model.WhatYouLearn;
                department.JobTitles = model.JobTitles;
                department.StartingSalaryMin = model.StartingSalaryMin;
                department.StartingSalaryMax = model.StartingSalaryMax;
                department.JobDemand = model.JobDemand;
                department.DifficultyLevel = model.DifficultyLevel;
                department.SkillsRequired = model.SkillsRequired;

                // Handle new image upload
                if (model.Image != null && model.Image.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image.FileName);
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "departments");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(fileStream);
                    }

                    department.ImagePath = "/images/departments/" + fileName;
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Department updated successfully!";
                return RedirectToAction("Departments");
            }

            return View(model);
        }

        // Delete Department
        [HttpPost]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            if (!IsLoggedIn())
                return Json(new { success = false, message = "Not logged in" });

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return Json(new { success = false, message = "Department not found" });
            }

            department.IsActive = false;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Department deleted successfully" });
        }

        // Manage Quiz Questions
        public async Task<IActionResult> QuizQuestions()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var questions = await _context.QuizQuestions
                .OrderBy(q => q.OrderIndex)
                .ToListAsync();

            return View(questions);
        }

        // View Quiz Results
        public async Task<IActionResult> QuizResults()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var results = await _context.QuizResults
                .Include(r => r.Department)
                .OrderByDescending(r => r.QuizDate)
                .Take(100)
                .ToListAsync();

            return View(results);
        }
    }
}
