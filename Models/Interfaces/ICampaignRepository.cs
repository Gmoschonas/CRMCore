using CRM.Shared.ViewModels;
using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface ICampaignRepository
    {
        Task<Campaigns> GetCampaign(Guid Id);
        Task<IEnumerable<Campaigns>> GetAllCampaign();
        Task<Campaigns> AddCampaign(Campaigns campaign);
        Task<Campaigns> UpdateCampaign(Campaigns campaignChanges);
        Task DeleteCampaign(Guid id);
    }
}
