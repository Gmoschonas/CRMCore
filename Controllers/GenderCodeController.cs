using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Customer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing gender codes
    [Route("api/[controller]")]
    [ApiController]
    public class GenderCodeController : ControllerBase
    {
        private readonly IGenderCodeRepository genderCodeRepository;

        // Constructor injecting gender code repository
        public GenderCodeController(IGenderCodeRepository genderCodeRepository)
        {
            this.genderCodeRepository = genderCodeRepository;
        }

        // Endpoint for retrieving all gender codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllGenderCode()
        {
            try
            {
                var result = await genderCodeRepository.GetAllGenderCode();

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
