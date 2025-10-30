using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface ICaseOriginCodeRepository
    {
        Task<CaseOriginCode> GetCaseOriginCode(int Id);
        Task<IEnumerable<CaseOriginCode>> GetAllCaseOriginCode();
        CaseOriginCode Add(CaseOriginCode CaseOriginCode);
        CaseOriginCode Update(CaseOriginCode CaseOriginCodeChanges);
        CaseOriginCode Delete(int id);
    }
}
