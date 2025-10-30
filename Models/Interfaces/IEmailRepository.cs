using CRM.Shared;
using CRM.Shared.ViewModels;

namespace CRM.API.Models.Interfaces
{
    public interface IEmailRepository
    {
        Task<Email> GetEmail(int Id);
        Task<IEnumerable<Email>> GetAllEmail();
        Task<IEnumerable<Email>> GetAllEmailByContactId(Guid contactId, bool IsContact);
        Task<Email> AddEmail(EmailViewModel email);
        Task<Email> UpdateEmail(EmailViewModel emailChanges);
        Task DeleteEmail(int id);
    }
}
