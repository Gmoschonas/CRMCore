using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Customer;
using CRM.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM.API.Controllers
{
    // Controller for managing account-account relations
    [Route("api/[controller]")]
    [ApiController]
    public class AccountAccountController : ControllerBase
    {
        private readonly IAccountAccountRepository accountAccountRepository;

        // Constructor injecting account account repository
        public AccountAccountController(IAccountAccountRepository accountAccountRepository)
        {
            this.accountAccountRepository = accountAccountRepository;
        }

        // Endpoint for retrieving all relation account-account by accountId
        [Authorize]
        [HttpGet(template: "RelationAccountAccountByAccounttId/{accountId:Guid}")]
        public async Task<IEnumerable<AccountAccountViewModel>> GetAllRelationAccountAccountByAccounttId(Guid accountId)
        {
            return await accountAccountRepository.GetAllRelationAccountAccountByAccounttId(accountId);
        }
    }
}
