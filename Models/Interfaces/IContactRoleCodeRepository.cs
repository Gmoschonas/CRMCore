using CRM.Shared;
using CRM.Shared.Customers;

namespace CRM.API.Models.Interfaces
{
    public interface IContactRoleCodeRepository
    {
        Task<ContactRoleCode> GetContactRoleCode(int Id);
        Task<IEnumerable<ContactRoleCode>> GetAllContactRoleCode();
        ContactRoleCode Add(ContactRoleCode ContactRoleCode);
        ContactRoleCode Update(ContactRoleCode ContactRoleCodeChanges);
        ContactRoleCode Delete(int id);
    }
}
