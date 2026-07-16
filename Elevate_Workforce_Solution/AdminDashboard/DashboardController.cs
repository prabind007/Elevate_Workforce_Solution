using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Elevate_Workforce_Solution.Data;
using Elevate_Workforce_Solution.EntityModel;
using Elevate_Workforce_Solution.Models;

namespace Elevate_Workforce_Solution.AdminDashboard
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly UserManager<ApplicationIdentityUser> _userManager;

        public DashboardController(ApplicationDbContext applicationDbContext, UserManager<ApplicationIdentityUser> userManager)
        {
            _applicationDbContext = applicationDbContext;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            DashboardViewModel model = new DashboardViewModel
            {
                VendorCount = _applicationDbContext.VendorOrganization.Count(x => !x.IsDeleted),
                JobListingCount = _applicationDbContext.JobDescription.Count(x => !x.IsDeleted)
            };

            ViewBag.CategoryCount = _applicationDbContext.Category.Count(x => !x.IsDeleted);
            ViewBag.OrganizationCount = _applicationDbContext.Organization.Count(x => !x.IsDeleted);
            ViewBag.UserCount = _applicationDbContext.Users.Count();
            ViewBag.ApplicationCount = _applicationDbContext.JobApplication.Count(x => !x.IsDeleted);

            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewBag.CurrentUserEmail = user.Email;
                ViewBag.CurrentRole = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "User";
            }

            return View(model);
        }
    }
}
