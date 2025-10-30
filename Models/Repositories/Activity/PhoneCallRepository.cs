using CRM.API.Models;
using CRM.API.Shared.Activity;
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
    // Repository for managing phone call records
    public class PhoneCallRepository : IPhoneCallRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public PhoneCallRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new phone call
        public async Task<PhoneCallViewModel> AddPhoneCall(PhoneCallViewModel phoneCall)
        {
            // Generate a new unique InteractionId
            Guid InteractionIdi = Guid.NewGuid();

            // Create a new CRM.Shared.Action instance
            CRM.Shared.Action s = new CRM.Shared.Action()
            {
                ActionId = InteractionIdi,
                CaseID = phoneCall.CaseID,
                ActionTypeID = 1,
                StatusCodeID = 1,
                InstanceTypeCodeID = 1,
                CreatedBy = "UserName",
                CreatedByDisplayName = "UserDisplayName",
                CreatedOn = DateTime.Now,
                ModifiedBy = "pber",
                ModifiedOn = DateTime.Now,
                ModifiedByDisplayName = "sd"
            };

            // Add the CRM.Shared.Action to the database
            var regult = await appDbContext.Action.AddAsync(s);

            // Create a new PhoneCall instance
            PhoneCall pc = new PhoneCall();
            pc.PhoneNumber = phoneCall.PhoneNumber;
            pc.ResponseID = phoneCall.ResponseID;
            pc.CreatedBy = phoneCall.CreatedBy;
            pc.CreatedByDisplayName = phoneCall.CreatedByDisplayName;
            pc.Note = phoneCall.Note;
            pc.CreatedOn = phoneCall.CreatedOn;
            pc.DirectionCodeID = phoneCall.DirectionCodeID;
            pc.ModifiedBy = phoneCall.ModifiedBy;
            pc.ModifiedByDisplayName = phoneCall.ModifiedByDisplayName;
            pc.ModifiedOn = phoneCall.ModifiedOn;
            pc.ActionID = InteractionIdi;

            // Add the PhoneCall to the database
            var result = await appDbContext.PhoneCall.AddAsync(pc);
            await appDbContext.SaveChangesAsync();

            return phoneCall;
        }

        // Method to delete a phone call by ID
        public async Task DeletePhoneCall(int id)
        {
            var result = await appDbContext.PhoneCall.FirstOrDefaultAsync(e => e.PhoneCallID == id);

            if (result != null)
            {
                appDbContext.PhoneCall.Remove(result);
                await appDbContext.SaveChangesAsync();
            }
        }

        // Method to retrieve all phone calls (not implemented)
        public Task<IEnumerable<PhoneCall>> GetAllPhoneCall()
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all phone calls related to a specific case
        public async Task<IEnumerable<PhoneCall>> GetAllPhoneCallByCaseId(Guid caseId)
        {
            return await appDbContext.PhoneCall
                .Where(pc => pc.Action.CaseID == caseId)
                .OrderByDescending(pc => pc.CreatedOn)
                .ToListAsync();
        }

        // Method to retrieve a phone call by ID
        public async Task<PhoneCall> GetPhoneCall(int Id)
        {
            return await appDbContext.PhoneCall.Where(e => e.PhoneCallID == Id).FirstOrDefaultAsync();
        }

        // Method to update a phone call
        public async Task<PhoneCall> UpdatePhoneCall(PhoneCallViewModel phoneCallChanges)
        {
            var result = await appDbContext.PhoneCall.FirstOrDefaultAsync(e => e.PhoneCallID == phoneCallChanges.PhoneCallID);

            if (result != null)
            {
                result.PhoneNumber = phoneCallChanges.PhoneNumber;
                result.ResponseID = phoneCallChanges.ResponseID;
                result.Note = phoneCallChanges.Note;
                result.DirectionCodeID = phoneCallChanges.DirectionCodeID;
                result.ModifiedByDisplayName = phoneCallChanges.CreatedBy;
                result.ModifiedBy = phoneCallChanges.CreatedBy;
                result.ModifiedByDisplayName = phoneCallChanges.CreatedBy;
                result.ModifiedOn = DateTime.Now;

                await appDbContext.SaveChangesAsync();

                return result;
            }
            return null;
        }
    }
}
