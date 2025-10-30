using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IAccountRoleCodeRepository
    {
        Task<AccountRoleCode> GetAccountRoleCode(int Id);
        Task<IEnumerable<AccountRoleCode>> GetAllAccountRoleCode();
        AccountRoleCode Add(AccountRoleCode AccountRoleCode);
        AccountRoleCode Update(AccountRoleCode AccountRoleCodeChanges);
        AccountRoleCode Delete(int id);
    }
}
