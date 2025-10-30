using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Customer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing education codes
    [Route("api/[controller]")]
    [ApiController]
    public class EducationCodeController : ControllerBase
    {
        private readonly IEducationCodeRepository educationCodeRepository;

        // Constructor injecting education code repository
        public EducationCodeController(IEducationCodeRepository educationCodeRepository)
        {
            this.educationCodeRepository = educationCodeRepository;
        }

        // Endpoint for retrieving all education codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllEducationCode()
        {
            try
            {
                var result = await educationCodeRepository.GetAllEducationCode();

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
