using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface ICampaignStatusCodeRepository
    {
        Task<CampaignStatusCode> GetCampaignStatusCode(int Id);
        Task<IEnumerable<CampaignStatusCode>> GetAllCampaignStatusCode();
        CampaignStatusCode Add(CampaignStatusCode CampaignStatusCode);
        CampaignStatusCode Update(CampaignStatusCode CampaignStatusCodeChanges);
        CampaignStatusCode Delete(int id);
    }
}
