using CRM.Shared;
using CRM.Shared.ViewModels;

namespace CRM.API.Models
{
    public interface IPhoneRepository
    {
        Task<Phone> GetPhone(Guid Id);
        Task<IEnumerable<Phone>> GetAllPhone();
        Task<IEnumerable<Phone>> GetAllPhoneByContactId(Guid contactId, bool isContact);
        Task<Phone> UpdatePhone(PhoneViewModel PhoneChanges);
        Task<Phone> AddPhone(PhoneViewModel phone);

        Task DeletePhone(Guid id);
    }
}