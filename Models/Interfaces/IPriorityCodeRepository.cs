using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IPriorityCodeRepository
    {
        Task<PriorityCode> GetPriorityCode(int Id);
        Task<IEnumerable<PriorityCode>> GetAllPriorityCode();
        PriorityCode Add(PriorityCode PriorityCode);
        PriorityCode Update(PriorityCode PriorityCodeChanges);
        PriorityCode Delete(int id);
    }
}
