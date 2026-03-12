using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeptWise.Data;
using DeptWise.Models;
using DeptWise.ViewModels;

namespace DeptWise.Controllers
{
    public class QuizController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuizController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Start Quiz
        public IActionResult Start()
        {
            return View();
        }

        // Take Quiz
        [HttpPost]
        public async Task<IActionResult> Start(QuizStartViewModel model)
        {
            // Store user info in session (optional)
            if (!string.IsNullOrEmpty(model.UserName))
            {
                HttpContext.Session.SetString("QuizUserName", model.UserName);
            }
            if (!string.IsNullOrEmpty(model.UserEmail))
            {
                HttpContext.Session.SetString("QuizUserEmail", model.UserEmail);
            }

            // Get first question
            var questions = await _context.QuizQuestions
                .Where(q => q.IsActive)
                .OrderBy(q => q.OrderIndex)
                .ToListAsync();

            if (!questions.Any())
            {
                TempData["Error"] = "No quiz questions available!";
                return RedirectToAction("Index", "Home");
            }

            // Store session ID
            var sessionId = Guid.NewGuid().ToString();
            HttpContext.Session.SetString("QuizSessionId", sessionId);

            // Initialize answers list
            HttpContext.Session.SetString("QuizAnswers", "");

            return RedirectToAction("Question", new { index = 0 });
        }

        // Display Question
        public async Task<IActionResult> Question(int index)
        {
            var questions = await _context.QuizQuestions
                .Where(q => q.IsActive)
                .OrderBy(q => q.OrderIndex)
                .ToListAsync();

            if (index >= questions.Count)
            {
                return RedirectToAction("Results");
            }

            ViewBag.CurrentIndex = index;
            ViewBag.TotalQuestions = questions.Count;
            ViewBag.Progress = ((index + 1) * 100) / questions.Count;

            return View(questions[index]);
        }

        // Submit Answer
        [HttpPost]
        public async Task<IActionResult> SubmitAnswer(int questionId, int selectedOption, int currentIndex)
        {
            // Store answer in session
            var answers = HttpContext.Session.GetString("QuizAnswers") ?? "";
            answers += $"{questionId}:{selectedOption},";
            HttpContext.Session.SetString("QuizAnswers", answers);

            // Move to next question
            var questions = await _context.QuizQuestions
                .Where(q => q.IsActive)
                .OrderBy(q => q.OrderIndex)
                .ToListAsync();

            if (currentIndex + 1 >= questions.Count)
            {
                return RedirectToAction("Results");
            }

            return RedirectToAction("Question", new { index = currentIndex + 1 });
        }

        // Calculate & Show Results
        public async Task<IActionResult> Results()
        {
            var answersString = HttpContext.Session.GetString("QuizAnswers");
            if (string.IsNullOrEmpty(answersString))
            {
                return RedirectToAction("Start");
            }

            // Parse answers
            var departmentScores = new Dictionary<string, int>();
            var answers = answersString.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var answer in answers)
            {
                var parts = answer.Split(':');
                var questionId = int.Parse(parts[0]);
                var selectedOption = int.Parse(parts[1]);

                var question = await _context.QuizQuestions.FindAsync(questionId);
                if (question != null)
                {
                    string? departments = selectedOption switch
                    {
                        1 => question.Option1Departments,
                        2 => question.Option2Departments,
                        3 => question.Option3Departments,
                        _ => null
                    };

                    if (!string.IsNullOrEmpty(departments))
                    {
                        foreach (var dept in departments.Split(','))
                        {
                            var deptCode = dept.Trim();
                            if (!departmentScores.ContainsKey(deptCode))
                                departmentScores[deptCode] = 0;
                            departmentScores[deptCode]++;
                        }
                    }
                }
            }

            // Get top 5 departments
            var topDepartments = await _context.Departments
                .Where(d => d.IsActive)
                .ToListAsync();

            var recommendations = topDepartments
                .Select(d => new DepartmentRecommendation
                {
                    Department = d,
                    MatchScore = departmentScores.ContainsKey(d.Code)
                        ? (departmentScores[d.Code] * 100) / answers.Length
                        : 0,
                    MatchReason = GetMatchReason(departmentScores.ContainsKey(d.Code)
                        ? (departmentScores[d.Code] * 100) / answers.Length
                        : 0)
                })
                .OrderByDescending(r => r.MatchScore)
                .Take(5)
                .ToList();

            for (int i = 0; i < recommendations.Count; i++)
            {
                recommendations[i].Rank = i + 1;
            }

            var viewModel = new QuizResultsViewModel
            {
                Recommendations = recommendations,
                UserName = HttpContext.Session.GetString("QuizUserName"),
                UserEmail = HttpContext.Session.GetString("QuizUserEmail"),
                QuizDate = DateTime.Now
            };

            // Save results to database
            var sessionId = HttpContext.Session.GetString("QuizSessionId");
            foreach (var rec in recommendations)
            {
                var result = new QuizResult
                {
                    UserName = viewModel.UserName,
                    UserEmail = viewModel.UserEmail,
                    DepartmentId = rec.Department.DepartmentId,
                    MatchScore = rec.MatchScore,
                    MatchReason = rec.MatchReason,
                    SessionId = sessionId,
                    Answers = answersString
                };
                _context.QuizResults.Add(result);
            }
            await _context.SaveChangesAsync();

            return View("Results", viewModel);
        }

        private string GetMatchReason(int score)
        {
            if (score >= 80) return "Excellent match! Your interests and skills align perfectly.";
            if (score >= 60) return "Good match! This could be a great fit for you.";
            if (score >= 40) return "Moderate match. Consider exploring more about this field.";
            return "Low match. You might want to explore other options.";
        }
    }
}