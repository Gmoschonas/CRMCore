using Microsoft.AspNetCore.Identity;

namespace CRM.API.Models
{
    public class  CRMUser : IdentityUser
    {
        [PersonalData]
        public string? DisplayName { get; set; }
       
    }
}
