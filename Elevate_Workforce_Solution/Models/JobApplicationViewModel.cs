using System.ComponentModel.DataAnnotations;

namespace Elevate_Workforce_Solution.Models
{
    public class JobApplicationViewModel : CommonViewModel
    {
        public int JobApplicationId { get; set; }

        [Required]
        public int JobDescriptionId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress]
        [StringLength(150)]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        public string? ResumeFileName { get; set; }

        [Required(ErrorMessage = "Cover letter is required.")]
        [StringLength(1200)]
        public string CoverLetter { get; set; } = string.Empty;

        public string ApplicationStatus { get; set; } = "Pending";
        public DateTime AppliedDate { get; set; }

        public string? JobType { get; set; }
        public string? VendorName { get; set; }
        public string? CategoryName { get; set; }
        public string? JobLocation { get; set; }
        public string? OfferedSalary { get; set; }

        public List<JobApplicationViewModel> JobApplicationList { get; set; } = new List<JobApplicationViewModel>();
    }
}
