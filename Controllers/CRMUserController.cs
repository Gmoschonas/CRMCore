using CRM.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CRM.API.Controllers
{
    // Controller for managing CRM users
    [Route("api/[controller]")]
    [ApiController]
    public class CRMUserController : ControllerBase
    {
        private RoleManager<IdentityRole> roleManager;
        private UserManager<CRMUser> userManager;

        // Constructor injecting role manager and user manager
        public CRMUserController(RoleManager<IdentityRole> roleMgr, UserManager<CRMUser> userManager)
        {
            roleManager = roleMgr;
            this.userManager = userManager;
        }

        // Method to handle errors during identity operations
        private void Errors(IdentityResult result)
        {
            foreach (IdentityError error in result.Errors)
                ModelState.AddModelError("", error.Description);
        }

        // Endpoint for retrieving user data by username
        [Authorize]
        [HttpGet(template: "GetUserData/{username}")]
        public async Task<CRM.Shared.Models.UserIdentity> GetUserData(string username)
        {
            var user = await userManager.FindByNameAsync(username);

            CRM.Shared.Models.UserIdentity userData = new CRM.Shared.Models.UserIdentity();
            userData.DisplayName = user.DisplayName ?? user.UserName;
            userData.Username = user.UserName;

            var roleData = await userManager.GetRolesAsync(user);
            if (roleData[0] == "Admin")
            {
                userData.IsAdmin = true;
            }
            else
            { userData.IsAdmin = false; }

            return userData;
        }

        // Endpoint for registering a new user
        [Authorize]
        [HttpPost(template: "Register")]
        public async Task<CRM.Shared.Models.UserIdentity> Register(CRM.Shared.Models.UserIdentity userNew)
        {

            if (await userManager.FindByEmailAsync(userNew.Email) == null)
            {
                var user = new CRMUser
                {
                    Email = userNew.Email,
                    DisplayName = userNew.DisplayName,
                    UserName = userNew.Username
                };

                await userManager.CreateAsync(user, userNew.Password);
                if (userNew.IsAdmin)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
                else
                {
                    await userManager.AddToRoleAsync(user, "Member");
                }
            }

            var pname = await userManager.FindByEmailAsync(userNew.Email);

            return (userNew);
        }

    }
}
