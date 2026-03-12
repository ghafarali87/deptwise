using System.ComponentModel.DataAnnotations;

namespace DeptWise.Models
{
    public class QuizQuestion
    {
        [Key]
        public int QuestionId { get; set; }

        [Required]
        public string Question { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } // Interest, Skills, Personality

        [Required]
        public string Option1 { get; set; }

        [Required]
        public string Option2 { get; set; }

        [Required]
        public string Option3 { get; set; }

        // Scoring for each option (which departments match)
        public string? Option1Departments { get; set; } // CS,SE,AI (comma separated)

        public string? Option2Departments { get; set; }

        public string? Option3Departments { get; set; }

        public int OrderIndex { get; set; }

        public bool IsActive { get; set; } = true;
    }
}