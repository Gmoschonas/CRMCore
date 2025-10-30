using CRM.Shared;
using CRM.Shared.Campaign;
using CRM.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CRM.API.Models
{
    // Repository for managing phone records
    public class PhoneRepository : IPhoneRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public PhoneRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new phone record
        public async Task<Phone> AddPhone(PhoneViewModel phone)
        {
            // Create a new Phone instance
            Phone ph = new();
            ph.PhoneNumber = phone.PhoneNumber;
            ph.CreatedBy = phone.CreatedBy;
            ph.CreatedByDisplayName = phone.CreatedBy;
            ph.ModifiedByDisplayName = phone.CreatedBy;
            ph.CreatedOn = DateTime.Now;
            ph.ModifiedBy = phone.CreatedBy;
            ph.ModifiedOn = DateTime.Now;
            ph.PhoneNetworkID = phone.PhoneNetworkID;
            ph.PhoneStatusID = 1; // Assuming default status ID is 1
            ph.PhoneTypeID = phone.PhoneTypeID;
            ph.ContactID = phone.ContactID;
            ph.AccountID = phone.AccountID;

            // Add the Phone to the database
            var result = await appDbContext.Phone.AddAsync(ph);
            await appDbContext.SaveChangesAsync();
            return result.Entity;
        }

        // Method to delete a phone record by ID
        public async System.Threading.Tasks.Task DeletePhone(Guid id)
        {
            var result = await appDbContext.Phone.FirstOrDefaultAsync(e => e.PhoneID == id);

            if (result != null)
            {
                appDbContext.Phone.Remove(result);
                await appDbContext.SaveChangesAsync();
            }
        }

        // Method to retrieve all phone records (not implemented)
        public Task<IEnumerable<Phone>> GetAllPhone()
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all phone records related to a contact or an account
        public async Task<IEnumerable<Phone>> GetAllPhoneByContactId(Guid contactId, bool isContact)
        {
            if (isContact)
            {
                return await appDbContext.Phone
                    .Where(e => e.ContactID == contactId)
                    .Include(a => a.PhoneNetwork)
                    .Include(a => a.PhoneType)
                    .ToListAsync();
            }
            else
            {
                return await appDbContext.Phone
                    .Where(e => e.AccountID == contactId)
                    .Include(a => a.PhoneNetwork)
                    .Include(a => a.PhoneType)
                    .ToListAsync();
            }
        }

        // Method to retrieve a phone record by ID
        public async Task<Phone> GetPhone(Guid Id)
        {
            return await appDbContext.Phone.Where(e => e.PhoneID == Id).FirstOrDefaultAsync();
        }

        // Method to update a phone record
        public async Task<Phone> UpdatePhone(PhoneViewModel PhoneChanges)
        {
            var result = await appDbContext.Phone.FirstOrDefaultAsync(e => e.PhoneID == PhoneChanges.PhoneID);

            if (result != null)
            {
                result.PhoneNumber = PhoneChanges.PhoneNumber;
                result.ContactID = PhoneChanges.ContactID;
                result.AccountID = PhoneChanges.AccountID;
                result.PhoneNetworkID = PhoneChanges.PhoneNetworkID;
                result.PhoneTypeID = PhoneChanges.PhoneTypeID;
                result.ModifiedByDisplayName = PhoneChanges.CreatedBy;
                result.ModifiedBy = PhoneChanges.CreatedBy;
                result.ModifiedByDisplayName = PhoneChanges.CreatedBy;
                result.ModifiedOn = DateTime.Now;

                await appDbContext.SaveChangesAsync();

                return result;
            }

            return null;
        }
    }
}
