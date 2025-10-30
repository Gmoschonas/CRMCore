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
    // Repository implementation for managing email data
    public class EmailRepository : IEmailRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public EmailRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new email
        public async Task<Email> AddEmail(EmailViewModel email)
        {
            // Create a new email object
            Email em = new();
            em.EmailAddress = email.EmailAddress;
            em.CreatedBy = email.CreatedBy;
            em.CreatedByDisplayName = email.CreatedBy;
            em.ModifiedByDisplayName = email.CreatedBy;
            em.CreatedOn = DateTime.Now;
            em.ModifiedBy = email.CreatedBy;
            em.ModifiedOn = DateTime.Now;
            em.EmailTypeID = email.EmailTypeID;
            em.IsActive = true;
            em.ContactID = email.ContactID;
            em.AccountID = email.AccountID;
            em.Info = email.Info;

            // Add the email to the context and save changes
            var result = await appDbContext.Email.AddAsync(em);
            await appDbContext.SaveChangesAsync();

            return result.Entity;
        }

        // Method to delete an email by ID
        public async Task DeleteEmail(int id)
        {
            var result = await appDbContext.Email
                                      .FirstOrDefaultAsync(e => e.EmailID == id);

            // If the email is found, remove it and save changes
            if (result != null)
            {
                appDbContext.Email.Remove(result);
                await appDbContext.SaveChangesAsync();
            }
        }

        // Method to retrieve all emails (not implemented)
        public Task<IEnumerable<Email>> GetAllEmail()
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all emails by contact ID
        public async Task<IEnumerable<Email>> GetAllEmailByContactId(Guid contactId, bool isContact)
        {
            // Retrieve emails based on contact ID or account ID
            if (isContact)
            {
                return await appDbContext.Email
                    .Where(e => e.ContactID == contactId)
                    .ToListAsync();
            }
            else
            {
                return await appDbContext.Email
                    .Where(e => e.AccountID == contactId)
                    .ToListAsync();
            }
        }

        // Method to retrieve an email by ID
        public async Task<Email> GetEmail(int Id)
        {
            return await appDbContext.Email
                                       .Where(e => e.EmailID == Id)
                                       .FirstOrDefaultAsync();
        }

        // Method to update an email
        public async Task<Email> UpdateEmail(EmailViewModel EmailChanges)
        {
            var result = await appDbContext.Email
                                   .FirstOrDefaultAsync(e => e.EmailID == EmailChanges.EmailID);

            // If the email is found, update its properties and save changes
            if (result != null)
            {
                result.EmailAddress = EmailChanges.EmailAddress;
                result.ContactID = EmailChanges.ContactID;
                result.AccountID = EmailChanges.AccountID;
                result.Info = EmailChanges.Info;
                result.EmailTypeID = EmailChanges.EmailTypeID;
                result.ModifiedByDisplayName = EmailChanges.CreatedBy;
                result.ModifiedBy = EmailChanges.CreatedBy;
                result.ModifiedByDisplayName = EmailChanges.CreatedBy;
                result.ModifiedOn = DateTime.Now;

                await appDbContext.SaveChangesAsync();

                return result;
            }
            return null;
        }
    }
}
