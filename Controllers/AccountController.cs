using CRM.API.Models;
using CRM.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CRM.API.Controllers
{
    // Controller for managing accounts
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository accountRepository;

        // Constructor injecting account repository
        public AccountController(IAccountRepository accountRepository)
        {
            this.accountRepository = accountRepository;
        }

        // Endpoint for retrieving an account by accountId
        [Authorize]
        [HttpGet("{accountId:Guid}")]
        public async Task<ActionResult<Account>> GetAccountByAccountID(Guid accountId)
        {
            try
            {
                var result = await accountRepository.GetAccountByAccountID(accountId);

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

        // Endpoint for creating a new account
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Account>> CreateAccount(Account account)
        {
            try
            {
                if (account == null)
                    return BadRequest();

                var createdAccount = await accountRepository.Add(account);

                // Returning the created account with a 201 status code
                return CreatedAtAction(nameof(createdAccount),
                    new { id = createdAccount.AccountID }, createdAccount);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new Contact record");
            }
        }

        // Endpoint for updating an existing account
        [Authorize]
        [HttpPut("{id:Guid}")]
        public async Task<ActionResult<Account>> UpdateAccount(Guid id, Account account)
        {
            try
            {
                if (id != account.AccountID)
                    return BadRequest("account ID mismatch");

                var accountToUpdate = await accountRepository.GetAccountByAccountID(id);

                if (accountToUpdate == null)
                {
                    return NotFound($"account with Id = {id} not found");
                }

                return await accountRepository.Update(account);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating account record");
            }
        }

        // Endpoint for deleting an account by accountId
        [Authorize]
        [HttpDelete("{id:Guid}")]
        public async Task<ActionResult> DeleteAccount(Guid id)
        {
            try
            {
                var contactToDelete = await accountRepository.GetAccountByAccountID(id);

                if (contactToDelete == null)
                {
                    return NotFound($"account with Id = {id} not found");
                }

                await accountRepository.Delete(id);

                return Ok($"account with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting account record");
            }
        }
    }
}
