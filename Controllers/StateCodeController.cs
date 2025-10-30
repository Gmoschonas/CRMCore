using CRM.API.Models;
using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateCodeController : ControllerBase
    {
        private readonly IStateCodeRepository stateCodeRepository;

        public StateCodeController(IStateCodeRepository stateCodeRepository)
        {
            this.stateCodeRepository = stateCodeRepository;


        }
        [Authorize]
        [HttpGet()]

        public async Task<ActionResult> GetAllStateCode()
        {
            try
            {

                var result = await stateCodeRepository.GetAllStateCode();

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
