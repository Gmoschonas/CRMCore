using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IFamilyStatusCodeRepository
    {
        Task<FamilyStatusCode> GetFamilyStatusCode(int Id);
        Task<IEnumerable<FamilyStatusCode>> GetAllFamilyStatusCode();
        FamilyStatusCode Add(FamilyStatusCode FamilyStatusCode);
        FamilyStatusCode Update(FamilyStatusCode FamilyStatusCodeChanges);
        FamilyStatusCode Delete(int id);
    }
}
