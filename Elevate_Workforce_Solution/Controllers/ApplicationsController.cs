using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Elevate_Workforce_Solution.Data;
using Elevate_Workforce_Solution.Models;
using Elevate_Workforce_Solution.Utilities;
using System.Security.Claims;

namespace Elevate_Workforce_Solution.Controllers
{
    [Authorize]
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public ApplicationsController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public IActionResult Index(string? status)
        {
            int? currentVendorOrgId = null;

            if (User.IsInRole("Vendor"))
            {
                currentVendorOrgId = CommonUtilities.GetCurrentUserId(_applicationDbContext, User.FindFirstValue(ClaimTypes.NameIdentifier));
            }

            var query = from a in _applicationDbContext.JobApplication
                        join j in _applicationDbContext.JobDescription on a.JobDescriptionId equals j.JobDescriptionId
                        join v in _applicationDbContext.VendorOrganization on j.vendorOrgId equals v.VendorOrgId
                        join c in _applicationDbContext.Category on j.CategoryId equals c.CategoryId
                        where a.IsDeleted == false && j.IsDeleted == false
                        select new
                        {
                            Application = a,
                            Job = j,
                            Vendor = v,
                            Category = c
                        };

            if (currentVendorOrgId.HasValue)
            {
                query = query.Where(x => x.Job.vendorOrgId == currentVendorOrgId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => x.Application.ApplicationStatus == status);
            }

            JobApplicationViewModel model = new JobApplicationViewModel
            {
                JobApplicationList = query
                    .OrderByDescending(x => x.Application.CreatedDate)
                    .Select(x => new JobApplicationViewModel
                    {
                        JobApplicationId = x.Application.JobApplicationId,
                        JobDescriptionId = x.Application.JobDescriptionId,
                        FullName = x.Application.FullName,
                        EmailAddress = x.Application.EmailAddress,
                        PhoneNumber = x.Application.PhoneNumber,
                        ResumeFileName = x.Application.ResumeFileName,
                        CoverLetter = x.Application.CoverLetter,
                        ApplicationStatus = x.Application.ApplicationStatus,
                        AppliedDate = x.Application.CreatedDate,
                        JobType = x.Job.JobType,
                        VendorName = x.Vendor.VendorOrgName,
                        CategoryName = x.Category.CategoryName,
                        JobLocation = x.Job.JobLocation,
                        OfferedSalary = x.Job.OfferedSalary
                    })
                    .ToList()
            };

            ViewBag.SelectedStatus = status;
            return View(model);
        }

        public IActionResult Details(int id)
        {
            var application = (from a in _applicationDbContext.JobApplication
                               join j in _applicationDbContext.JobDescription on a.JobDescriptionId equals j.JobDescriptionId
                               join v in _applicationDbContext.VendorOrganization on j.vendorOrgId equals v.VendorOrgId
                               join c in _applicationDbContext.Category on j.CategoryId equals c.CategoryId
                               where a.JobApplicationId == id && a.IsDeleted == false
                               select new JobApplicationViewModel
                               {
                                   JobApplicationId = a.JobApplicationId,
                                   JobDescriptionId = a.JobDescriptionId,
                                   FullName = a.FullName,
                                   EmailAddress = a.EmailAddress,
                                   PhoneNumber = a.PhoneNumber,
                                   ResumeFileName = a.ResumeFileName,
                                   CoverLetter = a.CoverLetter,
                                   ApplicationStatus = a.ApplicationStatus,
                                   AppliedDate = a.CreatedDate,
                                   JobType = j.JobType,
                                   VendorName = v.VendorOrgName,
                                   CategoryName = c.CategoryName,
                                   JobLocation = j.JobLocation,
                                   OfferedSalary = j.OfferedSalary
                               }).FirstOrDefault();

            if (application == null)
            {
                return NotFound();
            }

            return View(application);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string applicationStatus)
        {
            var allowedStatuses = new[] { "Pending", "Reviewed", "Shortlisted", "Rejected" };

            if (!allowedStatuses.Contains(applicationStatus))
            {
                TempData["ErrorMessage"] = "Invalid application status.";
                return RedirectToAction(nameof(Index));
            }

            var application = _applicationDbContext.JobApplication.FirstOrDefault(x => x.JobApplicationId == id && x.IsDeleted == false);

            if (application == null)
            {
                return NotFound();
            }

            application.ApplicationStatus = applicationStatus;
            application.UpdatedDate = DateTime.Now;
            _applicationDbContext.JobApplication.Update(application);
            _applicationDbContext.SaveChanges();

            TempData["SuccessMessage"] = "Application status updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
