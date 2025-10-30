using CRM.API.Models;
using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing address type codes
    [Route("api/[controller]")]
    [ApiController]
    public class AddressTypeCodeController : ControllerBase
    {
        private readonly IAddressTypeCodeRepository addressTypeCodeRepository;

        // Constructor injecting address type code repository
        public AddressTypeCodeController(IAddressTypeCodeRepository addressTypeCodeRepository)
        {
            this.addressTypeCodeRepository = addressTypeCodeRepository;
        }

        // Endpoint for retrieving all address type codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllPhoneNetwork()
        {
            try
            {
                var result = await addressTypeCodeRepository.GetAllAddressTypeCode();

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
