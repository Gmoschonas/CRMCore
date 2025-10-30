using CRM.API.Interfaces;
using CRM.API.Models;
using CRM.Shared;
using CRM.Shared.Campaign;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CRM.Shared.ViewModels;

namespace CRM.API.Shared.Activity
{
    // Repository implementation for managing actions
    public class ActionRepository : IActionRepository
    {
        private readonly AppDbContext appDbContext;
        private readonly ILogger<ActionRepository> logger;

        // Constructor injecting AppDbContext and ILogger<ActionRepository>
        public ActionRepository(AppDbContext appDbContext, ILogger<ActionRepository> logger)
        {
            this.appDbContext = appDbContext;
            this.logger = logger;
        }

        // Method to add an action (not implemented)
        public CRM.Shared.Action Add(CRM.Shared.Action action)
        {
            throw new NotImplementedException();
        }

        // Method to delete an action by ID (not implemented)
        public CRM.Shared.Action Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve an action by ID (not implemented)
        public Task<CRM.Shared.Action> GetAction(Guid Id)
        {
            throw new NotImplementedException();
        }

        // Method to update an action (not implemented)
        public CRM.Shared.Action Update(CRM.Shared.Action actionChanges)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all actions by case ID
        public async Task<IEnumerable<CRM.Shared.Action>> GetAllActionsByCaseId(Guid caseId)
        {
            return await this.appDbContext.Action.Where(e => e.CaseID == caseId).ToListAsync();
            // Alternative method:
            // return await appDbContext.Action
            //     .Include(chat => chat.Chat ?? new Chat()).Where(a => a.Chat.ChatID != null)
            //     .ToListAsync();
        }

        // Method to retrieve all actions (not implemented)
        public Task<IEnumerable<CRM.Shared.Action>> GetAllAction()
        {
            throw new NotImplementedException();
        }

        // Method to retrieve the last 10 actions with details
        public async Task<IEnumerable<LastActionsCloseViewModel>> GetLastActions()
        {
            // Query to select the last 10 actions with specific details
            List<LastActionsCloseViewModel> viewModel = await appDbContext.Action
                .Include(s => s.StatusCode)
                .Include(a => a.ActionType)
                .Include(i => i.InstanceTypeCode)
                .OrderByDescending(a => a.CreatedOn) // Order by CreatedOn in descending order
                .Take(10) // Select top 10 records
                .Select(l => new LastActionsCloseViewModel
                {
                    ActionId = l.ActionId,
                    InstanceTypeCodeName = l.InstanceTypeCode.Name,
                    StatusCodeName = l.StatusCode.Name,
                    ActionTypeDescription = l.ActionType.Description,
                    CreatedByDisplayName = l.CreatedByDisplayName,
                    CreatedOn = l.CreatedOn
                })
                .ToListAsync();

            return viewModel;
        }
    }
}
