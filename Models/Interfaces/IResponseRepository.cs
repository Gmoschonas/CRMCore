using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IResponseRepository
    {
        Task<IEnumerable<Response>> GetResponses();

    }
}
