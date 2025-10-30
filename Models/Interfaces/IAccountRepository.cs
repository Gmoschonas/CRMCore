using CRM.Shared;

namespace CRM.API.Models
{
    public interface IAccountRepository
    {
        Task<IEnumerable<Account>> GetAllAccount();
        Task<Account> GetAccountByAccountID(Guid accountId);
        Task<Account> Add(Account Account);
        Task<Account> Update(Account AccountChanges);
        Task Delete(Guid id);
    }
}
