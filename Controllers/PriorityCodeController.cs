using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing priority codes
    [Route("api/[controller]")]
    [ApiController]
    public class PriorityCodeController : ControllerBase
    {
        private readonly IPriorityCodeRepository priorityCodeRepository;

        // Constructor injecting priority code repository
        public PriorityCodeController(IPriorityCodeRepository priorityCodeRepository)
        {
            this.priorityCodeRepository = priorityCodeRepository;
        }

        // Endpoint for retrieving all priority codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllPriorityCode()
        {
            try
            {
                var result = await priorityCodeRepository.GetAllPriorityCode();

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
