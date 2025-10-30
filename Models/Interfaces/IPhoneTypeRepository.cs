using CRM.Shared.Customers;

namespace CRM.API.Models.Interfaces
{
    public interface IPhoneTypeRepository
    {
        Task<PhoneType> GetPhoneType(int Id);
        Task<IEnumerable<PhoneType>> GetAllPhoneType();
        PhoneType Add(PhoneType PhoneType);
        PhoneType Update(PhoneType PhoneTypeChanges);
        PhoneType Delete(int id);
    }
}
