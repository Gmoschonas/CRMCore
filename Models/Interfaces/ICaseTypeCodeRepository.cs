using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface ICaseTypeCodeRepository
    {
        Task<CaseTypeCode> GetCaseTypeCode(int Id);
        Task<IEnumerable<CaseTypeCode>> GetAllCaseTypeCode();
        CaseTypeCode Add(CaseTypeCode CaseTypeCode);
        CaseTypeCode Update(CaseTypeCode CaseTypeCodeChanges);
        CaseTypeCode Delete(int id);
    }
}
