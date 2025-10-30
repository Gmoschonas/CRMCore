using CRM.Shared;

namespace CRM.API.Models
{
    public interface IContactRepository
    {
        Task<IEnumerable<Contact>> GetAllContact();
        Task<IEnumerable<Account>> GetAllAccount();

        Task<Contact> GetContactByContactID(Guid contactId);
        Task<Contact> Add(Contact contact);
        Task<Contact> Update(Contact contactChanges);
        Task Delete(Guid id);
    }
}
