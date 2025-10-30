using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;
using System;

namespace CRM.API.Models.Repositories
{
    // Repository for managing campaigns
    public class CampaignRepository : ICampaignRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public CampaignRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new campaign
        public async Task<Campaigns> AddCampaign(Campaigns campaign)
        {
            var result = await appDbContext.Campaigns.AddAsync(campaign);
            await appDbContext.SaveChangesAsync();
            return result.Entity;
        }

        // Method to delete a campaign by ID
        public async Task DeleteCampaign(Guid id)
        {
            var result = await appDbContext.Campaigns
                           .FirstOrDefaultAsync(e => e.CampaignID == id);
            if (result != null)
            {
                appDbContext.Campaigns.Remove(result);
                await appDbContext.SaveChangesAsync();
            }
        }

        // Method to retrieve all campaigns
        public async Task<IEnumerable<Campaigns>> GetAllCampaign()
        {
            return await appDbContext.Campaigns
                                .Include(t => t.TypeCode)
                                .Include(s => s.StatusCode)
                                .Include(c => c.StateCode)
                                .ToListAsync();
        }

        // Method to retrieve a specific campaign by ID
        public async Task<Campaigns> GetCampaign(Guid Id)
        {
            return await appDbContext.Campaigns
                                            .Include(t => t.TypeCode)
                                            .Include(s => s.StatusCode)
                                            .Include(c => c.StateCode)
                                            .FirstOrDefaultAsync(c => c.CampaignID == Id);
        }

        // Method to update a campaign
        public async Task<Campaigns> UpdateCampaign(Campaigns campaignChanges)
        {
            var result = await appDbContext.Campaigns
                            .FirstOrDefaultAsync(e => e.CampaignID == campaignChanges.CampaignID);

            if (result != null)
            {
                // Updating campaign properties
                result.ModifiedBy = campaignChanges.ModifiedBy;
                result.ModifiedByDisplayName = campaignChanges.ModifiedByDisplayName;
                result.ModifiedOn = campaignChanges.ModifiedOn;
                result.ActualStart = campaignChanges.ActualStart;
                result.ActualEnd = campaignChanges.ActualEnd;
                result.BudgetedCost = campaignChanges.BudgetedCost;
                result.CampInsdate = campaignChanges.CampInsdate;
                result.CampStartStatus = campaignChanges.CampStartStatus;
                result.CodeName = campaignChanges.CodeName;
                result.Description = campaignChanges.Description;
                result.EmailAddress = campaignChanges.EmailAddress;
                result.Message = campaignChanges.Message;
                result.Name = campaignChanges.Name;
                result.Objective = campaignChanges.Objective;
                result.ProcessId = campaignChanges.ProcessId;
                result.ProposedEnd = campaignChanges.ProposedEnd;
                result.ProposedStart = campaignChanges.ProposedStart;
                result.StageId = campaignChanges.StageId;
                result.StateCode = campaignChanges.StateCode;
                result.StateCodeID = campaignChanges.StateCodeID;
                result.StatusCode = campaignChanges.StatusCode;
                result.StatusCodeID = campaignChanges.StatusCodeID;
                result.TypeCode = campaignChanges.TypeCode;
                result.TypeCodeID = campaignChanges.TypeCodeID;

                await appDbContext.SaveChangesAsync();

                return result;
            }

            return null;
        }
    }
}
