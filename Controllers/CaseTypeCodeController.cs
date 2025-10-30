using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing case type codes
    [Route("api/[controller]")]
    [ApiController]
    public class CaseTypeCodeController : ControllerBase
    {
        private readonly ICaseTypeCodeRepository caseTypeCodeRepository;

        // Constructor injecting case type code repository
        public CaseTypeCodeController(ICaseTypeCodeRepository caseTypeCodeRepository)
        {
            this.caseTypeCodeRepository = caseTypeCodeRepository;
        }

        // Endpoint for retrieving all case type codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllCaseTypeCode()
        {
            try
            {
                var result = await caseTypeCodeRepository.GetAllCaseTypeCode();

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
