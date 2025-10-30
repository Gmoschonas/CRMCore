using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IGenderCodeRepository
    {
        Task<GenderCode> GetGenderCode(int Id);
        Task<IEnumerable<GenderCode>> GetAllGenderCode();
        GenderCode Add(GenderCode GenderCode);
        GenderCode Update(GenderCode GenderCodeChanges);
        GenderCode Delete(int id);
    }
}
