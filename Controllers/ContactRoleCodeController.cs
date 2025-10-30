using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Customer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing contact role codes
    [Route("api/[controller]")]
    [ApiController]
    public class ContactRoleCodeController : ControllerBase
    {
        private readonly IContactRoleCodeRepository contactRoleCodeRepository;

        // Constructor injecting contact role code repository
        public ContactRoleCodeController(IContactRoleCodeRepository contactRoleCodeRepository)
        {
            this.contactRoleCodeRepository = contactRoleCodeRepository;
        }

        // Endpoint for retrieving all contact role codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllContactRoleCode()
        {
            try
            {
                // Retrieve all contact role codes asynchronously
                var result = await contactRoleCodeRepository.GetAllContactRoleCode();

                // If there are results, return OK
                if (result.Any())
                {
                    return Ok(result);
                }

                // If no results found, return NotFound
                return NotFound();
            }
            catch (Exception)
            {
                // Handle internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }
    }
}
