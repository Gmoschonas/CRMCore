using CRM.API.Models;
using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing industry codes
    [Route("api/[controller]")]
    [ApiController]
    public class IndustryCodeController : ControllerBase
    {
        private readonly IIndustryCodeRepository industryCodeRepository;

        // Constructor injecting industry code repository
        public IndustryCodeController(IIndustryCodeRepository industryCodeRepository)
        {
            this.industryCodeRepository = industryCodeRepository;
        }

        // Endpoint for retrieving all industry codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllIndustryCode()
        {
            try
            {
                var result = await industryCodeRepository.GetAllIndustryCode();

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
