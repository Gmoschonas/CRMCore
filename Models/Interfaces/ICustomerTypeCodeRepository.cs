using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface ICustomerTypeCodeRepository
    {
        Task<CustomerTypeCode> GetCustomerTypeCode(int Id);
        Task<IEnumerable<CustomerTypeCode>> GetAllCustomerTypeCode();
        CustomerTypeCode Add(CustomerTypeCode CustomerTypeCode);
        CustomerTypeCode Update(CustomerTypeCode CustomerTypeCodeChanges);
        CustomerTypeCode Delete(int id);
    }
}
