using System.ComponentModel.DataAnnotations;

namespace DeptWise.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(10)]
        public string Code { get; set; } // CS, SE, EE, etc.

        [Required]
        public string Description { get; set; }

        [Required]
        [StringLength(50)]
        public string Degree { get; set; } // BS, BE, BBA, etc.

        [Required]
        public int Duration { get; set; } = 4; // Years

        public string? ImagePath { get; set; }

        [Required]
        public string WhatYouLearn { get; set; } // Simple bullet points

        [Required]
        public string JobTitles { get; set; } // Comma separated

        [Required]
        public int StartingSalaryMin { get; set; }

        [Required]
        public int StartingSalaryMax { get; set; }

        [Required]
        [StringLength(20)]
        public string JobDemand { get; set; } // Low, Medium, High, Very High

        [Required]
        [Range(1, 10)]
        public int DifficultyLevel { get; set; } // 1-10 scale

        public string? SkillsRequired { get; set; } // Comma separated

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation
        //public ICollection<QuizResult> QuizResults { get; set; }
    }
}