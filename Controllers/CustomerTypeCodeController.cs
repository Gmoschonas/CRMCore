using CRM.API.Models;
using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing customer type codes
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerTypeCodeController : ControllerBase
    {
        private readonly ICustomerTypeCodeRepository customerTypeCodeRepository;

        // Constructor injecting customer type code repository
        public CustomerTypeCodeController(ICustomerTypeCodeRepository customerTypeCodeRepository)
        {
            this.customerTypeCodeRepository = customerTypeCodeRepository;
        }

        // Endpoint for retrieving all customer type codes
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllCustomerTypeCode()
        {
            try
            {
                var result = await customerTypeCodeRepository.GetAllCustomerTypeCode();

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
