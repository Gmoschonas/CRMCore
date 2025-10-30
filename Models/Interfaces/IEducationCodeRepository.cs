using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IEducationCodeRepository
    {
        Task<EducationCode> GetEducationCode(int Id);
        Task<IEnumerable<EducationCode>> GetAllEducationCode();
        EducationCode Add(EducationCode EducationCode);
        EducationCode Update(EducationCode EducationCodeChanges);
        EducationCode Delete(int id);
    }
}
