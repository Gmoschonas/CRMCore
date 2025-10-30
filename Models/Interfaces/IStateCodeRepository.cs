using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IStateCodeRepository
    {
        Task<StateCode> GetStateCode(int Id);
        Task<IEnumerable<StateCode>> GetAllStateCode();
        StateCode Add(StateCode StateCode);
        StateCode Update(StateCode StateCodeChanges);
        StateCode Delete(int id);
    }
}
