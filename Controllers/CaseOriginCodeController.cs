using CRM.API.Models;
using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing case origin codes
    [Route("api/[controller]")]
    [ApiController]
    public class CaseOriginCodeController : ControllerBase
    {
        private readonly ICaseOriginCodeRepository caseOriginCodeRepository;

        // Constructor injecting case origin code repository
        public CaseOriginCodeController(ICaseOriginCodeRepository caseOriginCodeRepository)
        {
            this.caseOriginCodeRepository = caseOriginCodeRepository;
        }

        // Endpoint for retrieving all case origin codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllCaseOriginCode()
        {
            try
            {
                var result = await caseOriginCodeRepository.GetAllCaseOriginCode();

                if (result.Any())
                {
                    return Ok(result);
                }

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
