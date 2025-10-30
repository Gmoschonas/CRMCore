using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Activity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippingMethodCodeController : ControllerBase
    {
        private readonly IShippingMethodCodeRepository shippingMethodCodeRepository;

        public ShippingMethodCodeController(IShippingMethodCodeRepository shippingMethodCodeRepository)
        {
            this.shippingMethodCodeRepository = shippingMethodCodeRepository;


        }
        [Authorize]
        [HttpGet()]

        public async Task<ActionResult> GetAllShippingMethodCode()
        {
            try
            {

                var result = await shippingMethodCodeRepository.GetAllShippingMethodCode();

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
