using System.ComponentModel.DataAnnotations;

namespace DataExporter.Dtos
{
    public class CreatePolicyDto
    {
        [Required(ErrorMessage = "Policy number is required.")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "Policy number must be exactly 8 characters.")]
        [RegularExpression(@"^HSCX\d{4}$", ErrorMessage = "Policy number must be in format 'HSCX' followed by 4 digits (e.g., HSCX1001).")]
        public string PolicyNumber { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Premium must be greater than 0.")]
        public decimal Premium { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartDate { get; set; }
    }
}
