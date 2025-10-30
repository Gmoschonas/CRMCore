using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IIndustryCodeRepository
    {
        Task<IndustryCode> GetIndustryCode(int Id);
        Task<IEnumerable<IndustryCode>> GetAllIndustryCode();
        IndustryCode Add(IndustryCode IndustryCode);
        IndustryCode Update(IndustryCode IndustryCodeChanges);
        IndustryCode Delete(int id);
    }
}
