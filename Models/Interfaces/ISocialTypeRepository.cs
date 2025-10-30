using CRM.Shared.Customers;

namespace CRM.API.Models.Interfaces
{
    public interface ISocialTypeRepository
    {
        Task<SocialType> GetSocialType(int Id);
        Task<IEnumerable<SocialType>> GetAllSocialType();
        SocialType Add(SocialType SocialType);
        SocialType Update(SocialType SocialTypeChanges);
        SocialType Delete(int id);
    }
}
