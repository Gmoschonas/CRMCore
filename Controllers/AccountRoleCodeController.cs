using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Customer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CRM.API.Controllers
{
    // Controller for managing account role codes
    [Route("api/[controller]")]
    [ApiController]
    public class AccountRoleCodeController : ControllerBase
    {
        private readonly IAccountRoleCodeRepository accountRoleCodeRepository;

        // Constructor injecting account role code repository
        public AccountRoleCodeController(IAccountRoleCodeRepository accountRoleCodeRepository)
        {
            this.accountRoleCodeRepository = accountRoleCodeRepository;
        }

        // Endpoint for retrieving all account role codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllAccountRoleCode()
        {
            try
            {
                var result = await accountRoleCodeRepository.GetAllAccountRoleCode();

                if (result.Any())
                {
                    // Returning OK status with the retrieved result
                    return Ok(result);
                }

                // Returning not found if no data found
                return NotFound();
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }
    }
}
