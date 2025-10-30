using CRM.Shared;
using CRM.Shared.Customers;
using CRM.Shared.ViewModels;

namespace CRM.API.Models.Interfaces
{
    public interface IContactContactRepository
    {
        Task<ContactContact> GetContactContact(Guid ContactId);
        Task<IEnumerable<ContactContact>> GetAllContactContact();
        Task<ContactContact> Add(ContactContact contactContact);
        ContactContact Update(ContactContact contactContact);
        ContactContact Delete(Guid contactId);
        Task<IEnumerable<ContactContactViewModel>> GetAllRelationContactByContactId(Guid ContactId);
    }
}
