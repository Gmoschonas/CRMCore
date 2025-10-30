using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface ITypeCodeRepository
    {
        Task<CRM.Shared.TypeCode> GetTypeCode(int Id);
        Task<IEnumerable<CRM.Shared.TypeCode>> GetAllTypeCode();
        CRM.Shared.TypeCode Add(CRM.Shared.TypeCode TypeCode);
        CRM.Shared.TypeCode Update(CRM.Shared.TypeCode TypeCodeChanges);
        CRM.Shared.TypeCode Delete(int id);
    }
}
