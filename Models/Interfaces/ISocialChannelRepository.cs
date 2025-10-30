using CRM.Shared.Customers;

namespace CRM.API.Models.Interfaces
{
    public interface ISocialChannelRepository
    {
        Task<SocialChannel> GetSocialChannel(int Id);
        Task<IEnumerable<SocialChannel>> GetAllSocialChannel();
        SocialChannel Add(SocialChannel SocialChannel);
        SocialChannel Update(SocialChannel SocialChannelChanges);
        SocialChannel Delete(int id);
    }
}
