using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeptWise.Models
{
    public class MarketData
    {
        [Key]
        public int MarketDataId { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }

        [Required]
        public int Year { get; set; } = DateTime.Now.Year;

        [Required]
        public int JobOpenings { get; set; }

        [Required]
        public int AverageSalary { get; set; }

        [Required]
        public decimal GrowthRate { get; set; } // Percentage

        public DateTime UpdatedDate { get; set; } = DateTime.Now;
    }
}