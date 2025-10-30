using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing phone types
    [Route("api/[controller]")]
    [ApiController]
    public class PhoneTypeController : ControllerBase
    {
        private readonly IPhoneTypeRepository phoneTypeRepository;

        // Constructor injecting phone type repository
        public PhoneTypeController(IPhoneTypeRepository phoneTypeRepository)
        {
            this.phoneTypeRepository = phoneTypeRepository;
        }

        // Endpoint for retrieving all phone types
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllPhoneType()
        {
            try
            {
                var result = await phoneTypeRepository.GetAllPhoneType();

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
