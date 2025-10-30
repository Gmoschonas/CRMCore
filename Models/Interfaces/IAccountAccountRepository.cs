using CRM.Shared;
using CRM.Shared.ViewModels;
namespace CRM.API.Models.Interfaces
{
    public interface IAccountAccountRepository
    {
        Task<AccountAccount> GetAccountAccount(Guid Id);
        Task<IEnumerable<AccountAccount>> GetAllAccountAccount();
        AccountAccount Add(AccountAccount AccountAccount);
        AccountAccount Update(AccountAccount AccountAccountChanges);
        AccountAccount Delete(Guid ContactId);
        Task<IEnumerable<AccountAccountViewModel>> GetAllRelationAccountAccountByAccounttId(Guid accountId);
    }
}
