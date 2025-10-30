using CRM.Shared;
using CRM.Shared.ViewModels;

namespace CRM.API.Models
{
    public interface ISocialRepository
    {
        Task<Social> GetSocial(int Id);
        Task<IEnumerable<Social>> GetAllSocial();
        Task<IEnumerable<Social>> GetAllSocialByContactId(Guid contactId, bool isContact);
        Task<Social> AddSocial(SocialViewModel social);
        Task<Social> UpdateSocial(SocialViewModel SocialChanges);
        Task DeleteSocial(int id);
    }
}
