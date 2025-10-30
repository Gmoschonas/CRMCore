using CRM.API.Models.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{  [Route("api/[controller]")]
        [ApiController]
    public class TypeCodeController : ControllerBase
    {
        private readonly ITypeCodeRepository typeCodeRepository;

        public TypeCodeController(ITypeCodeRepository typeCodeRepository)
        {
            this.typeCodeRepository = typeCodeRepository;


        }


        [Authorize]
        [HttpGet()]

        public async Task<ActionResult> GetAllTypeCode()
        {
            try
            {

                var result = await typeCodeRepository.GetAllTypeCode();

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
