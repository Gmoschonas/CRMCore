using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Activity;
using CRM.Shared;
using CRM.Shared.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing phone networks
    [Route("api/[controller]")]
    [ApiController]
    public class PhoneNetworkController : ControllerBase
    {
        private readonly IPhoneNetworkRepository phoneNetworkRepository;

        // Constructor injecting phone network repository
        public PhoneNetworkController(IPhoneNetworkRepository phoneNetworkRepository)
        {
            this.phoneNetworkRepository = phoneNetworkRepository;
        }

        // Endpoint for retrieving all phone networks
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllPhoneNetwork()
        {
            try
            {
                var result = await phoneNetworkRepository.GetAllPhoneNetwork();

                if (result.Any())
                {
                    return Ok(result);
                }

                return NotFound();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }
    }
}
