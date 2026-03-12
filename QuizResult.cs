using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeptWise.Models
{
    public class QuizResult
    {
        [Key]
        public int ResultId { get; set; }

        public string? UserName { get; set; }

        public string? UserEmail { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }

        [Required]
        public int MatchScore { get; set; } // 0-100

        public string? MatchReason { get; set; }

        [Required]
        public DateTime QuizDate { get; set; } = DateTime.Now;

        public string? SessionId { get; set; } // Track anonymous users

        // Store quiz answers (JSON format)
        public string? Answers { get; set; }
    }
}