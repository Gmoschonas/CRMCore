using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Customer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing family status codes
    [Route("api/[controller]")]
    [ApiController]
    public class FamilyStatusCodeController : ControllerBase
    {
        private readonly IFamilyStatusCodeRepository familyStatusCodeRepository;

        // Constructor injecting family status code repository
        public FamilyStatusCodeController(IFamilyStatusCodeRepository familyStatusCodeRepository)
        {
            this.familyStatusCodeRepository = familyStatusCodeRepository;
        }

        // Endpoint for retrieving all family status codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllFamilyStatusCode()
        {
            try
            {
                var result = await familyStatusCodeRepository.GetAllFamilyStatusCode();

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
