using Microsoft.AspNetCore.Identity;

namespace Elevate_Workforce_Solution.EntityModel
{
    public class ApplicationIdentityUser : IdentityUser
    {
        public int? OrgId { get; set; }
    }
}
