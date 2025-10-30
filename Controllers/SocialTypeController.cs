using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialTypeController : ControllerBase
    {
        private readonly ISocialTypeRepository socialTypeRepository;

        public SocialTypeController(ISocialTypeRepository socialTypeRepository)
        {
            this.socialTypeRepository = socialTypeRepository;


        }

        [Authorize]
        [HttpGet()]

        public async Task<ActionResult> GetAllPhoneNetwork()
        {
            try
            {

                var result = await socialTypeRepository.GetAllSocialType();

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
