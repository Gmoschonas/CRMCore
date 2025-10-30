using CRM.Shared.ViewModels;
using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IAccountContactRepository
    {
        Task<AccountContact> GetAccountContact(Guid accountId);
        Task<IEnumerable<AccountContact>> GetAllAccountContact();
        AccountContact Add(AccountContact AccountContact);
        AccountContact Update(AccountContact AccountContactChanges);
        AccountContact Delete(Guid ContactId);
    }
}
