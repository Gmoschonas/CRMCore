using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CRM.API.Controllers
{
    // Controller for managing account contacts
    [Route("api/[controller]")]
    [ApiController]
    public class AccountContactController : ControllerBase
    {
        private readonly IAccountContactRepository accountContactRepository;

        // Constructor injecting account contact repository
        public AccountContactController(IAccountContactRepository accountContactRepository)
        {
            this.accountContactRepository = accountContactRepository;
        }

        // Endpoint for retrieving an account contact by accountId
        [Authorize]
        [HttpGet("{accountId:Guid}")]
        public async Task<ActionResult<AccountContact>> GetAccountContact(Guid accountId)
        {
            try
            {
                var result = await accountContactRepository.GetAccountContact(accountId);

                if (result == null)
                {
                    return NotFound();
                }

                return result;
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
