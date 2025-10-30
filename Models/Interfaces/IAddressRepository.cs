using CRM.Shared;
using CRM.Shared.ViewModels;

namespace CRM.API.Models.Interfaces
{
    public interface IAddressRepository
    {
        Task<Address> GetAddress(int Id);
        Task<IEnumerable<Address>> GetAllAddress();
        Task<IEnumerable<Address>> GetAllAddressByContactId(Guid contactId, bool IsContact);
        Task<Address> AddAddress(AddressViewModel address);
        Task<Address> UpdateAddress(AddressViewModel AddressChanges);
        Task DeleteAddress(int id);
    }
}
