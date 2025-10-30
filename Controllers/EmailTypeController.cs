using CRM.API.Models;
using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing email types
    [Route("api/[controller]")]
    [ApiController]
    public class EmailTypeController : ControllerBase
    {
        private readonly IEmailTypeRepository emailTypeRepository;

        // Constructor injecting email type repository
        public EmailTypeController(IEmailTypeRepository emailTypeRepository)
        {
            this.emailTypeRepository = emailTypeRepository;
        }

        // Endpoint for retrieving all email types
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllPhoneNetwork()
        {
            try
            {
                var result = await emailTypeRepository.GetAllEmailType();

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
