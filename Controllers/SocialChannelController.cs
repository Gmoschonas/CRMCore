using CRM.API.Models;
using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialChannelController: ControllerBase
    {
        private readonly ISocialChannelRepository socialChannelRepository;

        public SocialChannelController(ISocialChannelRepository socialChannelRepository)
        {
            this.socialChannelRepository = socialChannelRepository;


        }
        [Authorize]
        [HttpGet()]

        public async Task<ActionResult> GetAllSocialChannel()
        {
            try
            {

                var result = await socialChannelRepository.GetAllSocialChannel();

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
