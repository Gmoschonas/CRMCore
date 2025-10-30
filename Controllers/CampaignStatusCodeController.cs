using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing campaign status codes
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignStatusCodeController : ControllerBase
    {
        private readonly ICampaignStatusCodeRepository campaignStatusCodeRepository;

        // Constructor injecting campaign status code repository
        public CampaignStatusCodeController(ICampaignStatusCodeRepository campaignStatusCodeRepository)
        {
            this.campaignStatusCodeRepository = campaignStatusCodeRepository;
        }

        // Endpoint for retrieving all campaign status codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllCampaignStatusCode()
        {
            try
            {
                var result = await campaignStatusCodeRepository.GetAllCampaignStatusCode();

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
