using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeptWise.Data;
using DeptWise.ViewModels;

namespace DeptWise.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public IActionResult Login()
        {
            // If already logged in, redirect to dashboard
            if (HttpContext.Session.GetInt32("AdminId") != null)
            {
                return RedirectToAction("Index", "Admin");
            }
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == model.Email &&
                                             u.Password == model.Password &&
                                             u.IsActive);

                if (user != null)
                {
                    // Set session
                    HttpContext.Session.SetInt32("AdminId", user.UserId);
                    HttpContext.Session.SetString("AdminName", user.FullName);

                    TempData["Success"] = "Login successful!";
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid email or password");
                }
            }
            return View(model);
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Logged out successfully!";
            return RedirectToAction("Login");
        }
    }
}