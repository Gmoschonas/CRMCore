using CRM.API.Models.Interfaces;
using CRM.Shared;
using CRM.Shared.Campaign;
using CRM.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CRM.API.Models.Repositories.Activity
{
    // Repository for managing social activities
    public class SocialRepository : ISocialRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public SocialRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new social activity
        public async Task<Social> AddSocial(SocialViewModel social)
        {
            // Create a new instance of Social
            Social em = new();
            em.UserId = social.UserId;
            em.CreatedBy = social.CreatedBy;
            em.CreatedByDisplayName = social.CreatedBy;
            em.ModifiedByDisplayName = social.CreatedBy;
            em.CreatedOn = DateTime.Now;
            em.ModifiedBy = social.CreatedBy;
            em.ModifiedOn = DateTime.Now;
            em.SocialChannelID = social.SocialChannelID;
            em.SocialTypeID = social.SocialTypeID;
            em.IsActive = true;
            em.ContactID = social.ContactID;
            em.AccountID = social.AccountID;
            em.Info = "";

            // Add the new social activity to the context
            var result = await appDbContext.Social.AddAsync(em);
            await appDbContext.SaveChangesAsync();
            return result.Entity;
        }

        // Method to delete a social activity by ID
        public async Task DeleteSocial(int id)
        {
            var result = await appDbContext.Social.FirstOrDefaultAsync(e => e.SocialID == id);

            if (result != null)
            {
                appDbContext.Social.Remove(result);
                await appDbContext.SaveChangesAsync();
            }
        }

        // Method to retrieve all social activities (not implemented)
        public Task<IEnumerable<Social>> GetAllSocial()
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all social activities by contact ID
        public async Task<IEnumerable<Social>> GetAllSocialByContactId(Guid contactId, bool isContact)
        {
            if (isContact)
            {
                // Retrieve social activities associated with a contact
                return await appDbContext.Social
                    .Where(e => e.ContactID == contactId)
                    .ToListAsync();
            }
            else
            {
                // Retrieve social activities associated with an account
                return await appDbContext.Social
                    .Where(e => e.AccountID == contactId)
                    .ToListAsync();
            }
        }

        // Method to retrieve a specific social activity by ID
        public async Task<Social> GetSocial(int Id)
        {
            return await appDbContext.Social
                .Where(e => e.SocialID == Id)
                .FirstOrDefaultAsync();
        }

        // Method to update a social activity
        public async Task<Social> UpdateSocial(SocialViewModel SocialChanges)
        {
            var result = await appDbContext.Social
                .FirstOrDefaultAsync(e => e.SocialID == SocialChanges.SocialID);

            if (result != null)
            {
                result.UserId = SocialChanges.UserId;
                result.ContactID = SocialChanges.ContactID;
                result.AccountID = SocialChanges.AccountID;
                result.Info = "";
                result.SocialChannelID = SocialChanges.SocialChannelID;
                result.SocialTypeID = SocialChanges.SocialTypeID;
                result.ModifiedByDisplayName = SocialChanges.CreatedBy;
                result.ModifiedBy = SocialChanges.CreatedBy;
                result.ModifiedByDisplayName = SocialChanges.CreatedBy;
                result.ModifiedOn = DateTime.Now;

                await appDbContext.SaveChangesAsync();
                return result;
            }
            return null;
        }
    }
}
