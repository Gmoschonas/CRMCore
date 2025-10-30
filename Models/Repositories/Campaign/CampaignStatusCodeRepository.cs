using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models
{
    // Repository for managing campaign status codes
    public class CampaignStatusCodeRepository : ICampaignStatusCodeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public CampaignStatusCodeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new campaign status code
        public CampaignStatusCode Add(CampaignStatusCode CampaignStatusCode)
        {
            throw new NotImplementedException();
        }

        // Method to delete a campaign status code by ID
        public CampaignStatusCode Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all campaign status codes
        public async Task<IEnumerable<CampaignStatusCode>> GetAllCampaignStatusCode()
        {
            return await appDbContext.CampaignStatusCode.ToListAsync();
        }

        // Method to retrieve a specific campaign status code by ID
        public Task<CampaignStatusCode> GetCampaignStatusCode(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update a campaign status code
        public CampaignStatusCode Update(CampaignStatusCode CampaignStatusCodeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
