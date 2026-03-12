using Deptwise.Models;
using DeptWise.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace DeptWise.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<QuizQuestion> QuizQuestions { get; set; }
        public DbSet<QuizResult> QuizResults { get; set; }
        public DbSet<MarketData> MarketData { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "Admin",
                    Email = "admin@deptwise.com",
                    Password = "admin123", // In production, hash this
                    Role = "Admin",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                }
            );

            // Seed Sample Departments
            modelBuilder.Entity<Department>().HasData(
                new Department
                {
                    DepartmentId = 1,
                    Name = "Computer Science",
                    Code = "CS",
                    Description = "Study of computers, programming, and technology",
                    Degree = "BS",
                    Duration = 4,
                    WhatYouLearn = "Programming, Algorithms, Database, Web Development, Mobile Apps",
                    JobTitles = "Software Engineer, Web Developer, App Developer, Data Scientist",
                    StartingSalaryMin = 60000,
                    StartingSalaryMax = 100000,
                    JobDemand = "Very High",
                    DifficultyLevel = 8,
                    SkillsRequired = "Programming, Logic, Problem Solving, Math",
                    IsActive = true
                },
                new Department
                {
                    DepartmentId = 2,
                    Name = "Software Engineering",
                    Code = "SE",
                    Description = "Focus on software development lifecycle and project management",
                    Degree = "BS",
                    Duration = 4,
                    WhatYouLearn = "Software Design, Project Management, Testing, Team Work",
                    JobTitles = "Software Engineer, Project Manager, Quality Assurance Engineer",
                    StartingSalaryMin = 55000,
                    StartingSalaryMax = 95000,
                    JobDemand = "High",
                    DifficultyLevel = 7,
                    SkillsRequired = "Programming, Communication, Team Work, Planning",
                    IsActive = true
                },
                new Department
                {
                    DepartmentId = 3,
                    Name = "Electrical Engineering",
                    Code = "EE",
                    Description = "Study of electrical systems, circuits, and power",
                    Degree = "BE",
                    Duration = 4,
                    WhatYouLearn = "Circuits, Electronics, Power Systems, Control Systems",
                    JobTitles = "Electrical Engineer, Power Engineer, Control Engineer",
                    StartingSalaryMin = 40000,
                    StartingSalaryMax = 70000,
                    JobDemand = "Medium",
                    DifficultyLevel = 9,
                    SkillsRequired = "Math, Physics, Problem Solving, Analytical Thinking",
                    IsActive = true
                }
            );

            // Seed Quiz Questions
            modelBuilder.Entity<QuizQuestion>().HasData(
                new QuizQuestion
                {
                    QuestionId = 1,
                    Question = "Do you enjoy working with computers and technology?",
                    Category = "Interest",
                    Option1 = "Yes, I love it!",
                    Option2 = "It's okay",
                    Option3 = "Not really",
                    Option1Departments = "CS,SE",
                    Option2Departments = "SE",
                    Option3Departments = "EE",
                    OrderIndex = 1,
                    IsActive = true
                },
                new QuizQuestion
                {
                    QuestionId = 2,
                    Question = "How much do you enjoy solving math problems?",
                    Category = "Skills",
                    Option1 = "Love solving them",
                    Option2 = "They're alright",
                    Option3 = "Not my thing",
                    Option1Departments = "CS,EE",
                    Option2Departments = "SE",
                    Option3Departments = "",
                    OrderIndex = 2,
                    IsActive = true
                },
                new QuizQuestion
                {
                    QuestionId = 3,
                    Question = "Do you prefer working on practical projects or theoretical concepts?",
                    Category = "Personality",
                    Option1 = "Practical projects",
                    Option2 = "Both equally",
                    Option3 = "Theoretical concepts",
                    Option1Departments = "SE",
                    Option2Departments = "CS,SE",
                    Option3Departments = "CS",
                    OrderIndex = 3,
                    IsActive = true
                }
            );
        }
    }
}