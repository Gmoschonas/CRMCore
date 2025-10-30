using CRM.API.Models;
using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing ownership codes
    [Route("api/[controller]")]
    [ApiController]
    public class OwnershipCodeController : ControllerBase
    {
        private readonly IOwnershipCodeRepository ownershipCodeRepository;

        // Constructor injecting ownership code repository
        public OwnershipCodeController(IOwnershipCodeRepository ownershipCodeRepository)
        {
            this.ownershipCodeRepository = ownershipCodeRepository;
        }

        // Endpoint for retrieving all ownership codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllOwnershipCode()
        {
            try
            {
                var result = await ownershipCodeRepository.GetAllOwnershipCode();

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
