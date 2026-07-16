using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Elevate_Workforce_Solution.Data;
using Elevate_Workforce_Solution.Models;
using Elevate_Workforce_Solution.EntityModel;
using System.Diagnostics;

namespace Elevate_Workforce_Solution.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext applicationDbContext, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _applicationDbContext = applicationDbContext;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            JobDescriptionViewModel model = new JobDescriptionViewModel();
            model.JobDescriptionList = (from i in _applicationDbContext.JobDescription
                                        join j in _applicationDbContext.Category on i.CategoryId equals j.CategoryId
                                        join k in _applicationDbContext.VendorOrganization on i.vendorOrgId equals k.VendorOrgId
                                        where i.IsDeleted == false
                                        select new JobDescriptionViewModel
                                        {
                                            JobDescriptionId = i.JobDescriptionId,
                                            vendorOrgId = i.vendorOrgId,
                                            CategoryId = i.CategoryId,
                                            JobType = i.JobType,
                                            Level = i.Level,
                                            VacancyNo = i.VacancyNo,
                                            EmployeeType = i.EmployeeType,
                                            JobLocation = i.JobLocation,
                                            OfferedSalary = i.OfferedSalary,
                                            DeadLine = i.DeadLine,
                                            EducationLevel = i.EducationLevel,
                                            ExperienceRequired = i.ExperienceRequired,
                                            OtherSpecification = i.OtherSpecification,
                                            JobWorkDescription = i.JobWorkDescription,
                                            VendorName = k.VendorOrgName,
                                            CategoryName = j.CategoryName,
                                            VendorImage = k.VendorOrgImage,
                                        }).ToList();
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult JobDetails(int id)
        {
            JobDescriptionViewModel model = new JobDescriptionViewModel();
            model.JobDescriptionList = (from i in _applicationDbContext.JobDescription
                                        join j in _applicationDbContext.Category on i.CategoryId equals j.CategoryId
                                        join k in _applicationDbContext.VendorOrganization on i.vendorOrgId equals k.VendorOrgId
                                        where i.IsDeleted == false && i.JobDescriptionId == id
                                        select new JobDescriptionViewModel
                                        {
                                            JobDescriptionId = i.JobDescriptionId,
                                            vendorOrgId = i.vendorOrgId,
                                            CategoryId = i.CategoryId,
                                            JobType = i.JobType,
                                            Level = i.Level,
                                            VacancyNo = i.VacancyNo,
                                            EmployeeType = i.EmployeeType,
                                            JobLocation = i.JobLocation,
                                            OfferedSalary = i.OfferedSalary,
                                            DeadLine = i.DeadLine,
                                            EducationLevel = i.EducationLevel,
                                            ExperienceRequired = i.ExperienceRequired,
                                            OtherSpecification = i.OtherSpecification,
                                            JobWorkDescription = i.JobWorkDescription,
                                            VendorName = k.VendorOrgName,
                                            CategoryName = j.CategoryName,
                                            VendorImage = k.VendorOrgImage,
                                            CreatedDate = i.CreatedDate,
                                        }).ToList();

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(JobApplicationViewModel model, IFormFile? resumeFile)
        {
            var job = _applicationDbContext.JobDescription
                .FirstOrDefault(x => x.JobDescriptionId == model.JobDescriptionId && x.IsDeleted == false);

            if (job == null)
            {
                TempData["ErrorMessage"] = "The selected job could not be found.";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please complete all required application fields.";
                return RedirectToAction("JobDetails", new { id = model.JobDescriptionId });
            }

            string? savedFileName = null;

            if (resumeFile != null && resumeFile.Length > 0)
            {
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                var extension = Path.GetExtension(resumeFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    TempData["ErrorMessage"] = "Only PDF, DOC and DOCX files are allowed for CV upload.";
                    return RedirectToAction("JobDetails", new { id = model.JobDescriptionId });
                }

                var uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Files", "Applications");
                Directory.CreateDirectory(uploadFolder);

                savedFileName = $"CV_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid():N}{extension}";
                var filePath = Path.Combine(uploadFolder, savedFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await resumeFile.CopyToAsync(stream);
                }
            }

            var application = new JobApplication
            {
                JobDescriptionId = model.JobDescriptionId,
                FullName = model.FullName,
                EmailAddress = model.EmailAddress,
                PhoneNumber = model.PhoneNumber,
                ResumeFileName = savedFileName,
                CoverLetter = model.CoverLetter,
                ApplicationStatus = "Pending",
                Status = true,
                CreatedDate = DateTime.Now,
                CreatedBy = 0,
                IsDeleted = false
            };

            _applicationDbContext.JobApplication.Add(application);
            await _applicationDbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your application has been submitted successfully.";
            return RedirectToAction("JobDetails", new { id = model.JobDescriptionId });
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}