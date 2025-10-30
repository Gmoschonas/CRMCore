using CRM.Shared;
using CRM.Shared.Customers;

namespace CRM.API.Models.Interfaces
{
    public interface IAddressTypeCodeRepository
    {
        Task<AddressTypeCode> GetAddressTypeCode(int Id);
        Task<IEnumerable<AddressTypeCode>> GetAllAddressTypeCode();
        AddressTypeCode Add(AddressTypeCode AddressTypeCode);
        AddressTypeCode Update(AddressTypeCode AddressTypeCodeChanges);
        AddressTypeCode Delete(int id);
    }
}
