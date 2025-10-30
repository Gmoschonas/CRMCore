using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IOwnershipCodeRepository
    {
        Task<OwnershipCode> GetOwnershipCode(int Id);
        Task<IEnumerable<OwnershipCode>> GetAllOwnershipCode();
        OwnershipCode Add(OwnershipCode OwnershipCode);
        OwnershipCode Update(OwnershipCode OwnershipCodeChanges);
        OwnershipCode Delete(int id);
    }
}
