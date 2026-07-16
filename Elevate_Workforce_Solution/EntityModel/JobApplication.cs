using System.ComponentModel.DataAnnotations;

namespace Elevate_Workforce_Solution.EntityModel
{
    public class JobApplication : Common
    {
        [Key]
        public int JobApplicationId { get; set; }

        [Required]
        public int JobDescriptionId { get; set; }

        [Required, StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string EmailAddress { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(255)]
        public string? ResumeFileName { get; set; }

        [Required, StringLength(1200)]
        public string CoverLetter { get; set; } = string.Empty;

        [Required, StringLength(40)]
        public string ApplicationStatus { get; set; } = "Pending";

        public JobDescription? JobDescription { get; set; }
    }
}
