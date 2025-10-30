using CRM.Shared;
using CRM.Shared.Campaign;
using CRM.Shared.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CRM.API.Models
{
    // Repository for managing cases
    public class CaseRepository : ICaseRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public CaseRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new case
        public async Task<Case> AddCase(Case caseNew)
        {
            var isContact = await appDbContext.Contacts
                                       .FirstOrDefaultAsync(e => e.ContactId == caseNew.CustomerId);
            if (isContact != null)
            {
                caseNew.ContactID = caseNew.CustomerId;
            }
            else
            {
                caseNew.AccountID = caseNew.CustomerId;
            }
            var result = await appDbContext.Case.AddAsync(caseNew);
            await appDbContext.SaveChangesAsync();
            return result.Entity;
        }

        // Method to delete a case by ID
        public async Task DeleteCase(Guid CaseId)
        {
            var result = await appDbContext.Case
                                       .FirstOrDefaultAsync(e => e.CaseID == CaseId);
            if (result != null)
            {
                appDbContext.Case.Remove(result);
                await appDbContext.SaveChangesAsync();
            }
        }

        // Method to retrieve a case by email (not implemented)
        public Task<Case> GetCaseByEmail(string email)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve a case by ID
        public async Task<Case> GetCaseById(Guid caseId)
        {
            return await appDbContext.Case.Include(a => a.PriorityCode)
                                .Include(st => st.ServiceStage)
                                .Include(p => p.Product)
                         .FirstOrDefaultAsync(e => e.CaseID == caseId);
        }

        // Method to retrieve cases by customer ID and type (contact or company)
        public async Task<IEnumerable<Case>> GetCaseByCustomerId(Guid customerId, bool isContact)
        {
            if (isContact)
            {
                return await appDbContext.Case
                    .Where(e => e.ContactID == customerId) // Use ContactID of the found contact
                    .ToListAsync();
            }
            else
            {
                return await appDbContext.Case
                    .Where(e => e.AccountID == customerId)
                    .ToListAsync();
            }
        }

        // Method to retrieve all cases with additional details
        public async Task<IEnumerable<ListCasesViewModel>> GetCases()
        {
            try
            {
                List<ListCasesViewModel> viewModel = await appDbContext.Case
                 .Include(a => a.Account)
                 .Include(c => c.Contact)
                 .Include(p => p.PriorityCode)
                 .Include(s => s.CaseTypeCode)
                 .Include(o => o.CaseOriginCode)
                 .Include(cam => cam.Campaign)
                 .Select(l => new ListCasesViewModel
                 {
                     DisplayName = l.DisplayName != null ? l.DisplayName : "Unknown",
                     Description = l.Description,
                     CaseID = l.CaseID,
                     ContactName = l.Contact != null ? l.Contact.FirstName : "Unknown", // Check if Contact is not null before accessing FirstName
                     PriorityCodeName = l.PriorityCode != null ? l.PriorityCode.Name : "Unknown",
                     CustomerName = l.Contact != null ? l.Contact.FirstName + " " + l.Contact.LastName : l.Account.Name,
                     AFM = l.Contact != null ? l.Contact.AFM : l.Account.AFM,
                     StatusCodeStateName = l.ServiceStageID != 3 ? "Open" : "Closed",
                     StatusCodeName = l.ServiceStage != null ? l.ServiceStage.Name : "Unknown",
                     CustomerType = l.Contact != null ? "Contact" : "Company",
                     CaseTypeCodeName = l.CaseTypeCode.Name,
                     CaseOriginCodeName = l.CaseOriginCode != null ? l.CaseOriginCode.Name : "Unknown",
                     CreatedByDisplayName = l.CreatedByDisplayName,
                     CreatedOn = l.CreatedOn,
                     CampaignName = l.Campaign.Name
                 })
                 .ToListAsync();

                return viewModel;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        // Method to retrieve a summary of cases and actions
        public async Task<CasesActionsSummaryViewModel> GetCasesActionsSummary()
        {
            var summary = await appDbContext.Case
                .Select(c => new
                {
                    IsOpen = c.ServiceStageID == 3 ? 1 : 0,
                    IsClosed = new[] { 1, 2 }.Contains(c.ServiceStageID) ? 1 : 0
                })
                .ToListAsync();

            int totalActions = await appDbContext.Action.CountAsync();

            int totalOpenCases = summary.Sum(s => s.IsOpen);
            int totalClosedCases = summary.Sum(s => s.IsClosed);

            var viewModel = new CasesActionsSummaryViewModel
            {
                OpenCases = totalOpenCases,
                ClosedCases = totalClosedCases,
                TotalCases = totalOpenCases + totalClosedCases,
                TotalActions = totalActions
            };

            return viewModel;
        }

        // Method to retrieve the count of open and closed cases by date
        public async Task<IEnumerable<CasesOpenCloseViewModel>> GetCasesOpenClose()
        {
            List<CasesOpenCloseViewModel> viewModel = await appDbContext.Case
                .Where(c => c.ServiceStageID == 3)
                .GroupBy(c => new { Date = c.ModifiedOn.HasValue ? (DateTime?)c.ModifiedOn.Value.Date : null, c.ServiceStageID })
                .Select(g => new CasesOpenCloseViewModel
                {
                    OpenCases = g.Sum(c => c.ServiceStageID == 3 ? 1 : 0),
                    ClosedCases = g.Sum(c => c.ServiceStageID == 5 ? 1 : 0),
                    Period = g.Key.Date.HasValue ? g.Key.Date.Value.Date : default
                })
                .GroupBy(g => g.Period)
                .Select(g => new CasesOpenCloseViewModel
                {
                    OpenCases = g.Sum(c => c.OpenCases),
                    ClosedCases = g.Sum(c => c.ClosedCases),
                    Period = g.Key
                })
                .ToListAsync();

            return viewModel;
        }

        // Method to retrieve the count of cases by service stage ID
        public async Task<IEnumerable<CaseSumStatusCodeViewModel>> GetCasesSumStatusCode()
        {
            List<CaseSumStatusCodeViewModel> viewModel = await appDbContext.Case
                .GroupBy(c => c.ServiceStageID)
                .Select(g => new CaseSumStatusCodeViewModel
                {
                    SumCases = g.Count(),
                })
                .ToListAsync();

            return viewModel;
        }

        // Method to update a case
        public async Task<Case> UpdateCase(CasesViewModel caseChanges)
        {


          



            var result = await appDbContext.Case
                .FirstOrDefaultAsync(e => e.CaseID == caseChanges.CaseID);

            if (result != null)
            {
                result.CampaignID = caseChanges.CampaignID;
                result.DisplayName = caseChanges.DisplayName;
                result.Description = caseChanges.Description;
                result.PriorityCodeID = caseChanges.PriorityCodeID;
                result.ProductID = caseChanges.ProductID;
                result.ContactID = caseChanges.ContactID;
                result.CasePauseMask = caseChanges.CasePauseMask;
                result.CaseIsInt = caseChanges.CaseIsInt;
                result.CaseCodeRelation = caseChanges.CaseCodeRelation;
                result.CaseTypeCodeID = caseChanges.CaseTypeCodeID;
                result.ServiceStageID = caseChanges.ServiceStageID;
                result.ActualServiceUnits = caseChanges.ActualServiceUnits;
                result.CustomerContacted = caseChanges.CustomerContacted;
                result.CustomerId = caseChanges.CustomerId;
                result.FollowupBy = caseChanges.FollowupBy;
                result.FollowUpTaskCreated = caseChanges.FollowUpTaskCreated;
                result.InfluenceScore = caseChanges.InfluenceScore;
                result.IsDecrementing = caseChanges.IsDecrementing;
                result.IsEscalated = caseChanges.IsEscalated;
                result.MasterId = caseChanges.MasterId;
                result.ParentCaseId = caseChanges.ParentCaseId;
                result.ResolveBy = caseChanges.ResolveBy;
                result.ResponseBy = caseChanges.ResponseBy;
                result.RouteCase = caseChanges.RouteCase;
                result.SentimentValue = caseChanges.SentimentValue;
                result.StageId = caseChanges.StageId;
                result.CaseOriginCodeID = caseChanges.CaseOriginCodeID;
                result.ModifiedBy = caseChanges.CreatedBy;
                result.ModifiedByDisplayName = caseChanges.CreatedByDisplayName;
                result.ModifiedOn = DateTime.Now;

                var isContact = await appDbContext.Contacts
                    .FirstOrDefaultAsync(e => e.ContactId == caseChanges.CustomerId);
                if (isContact != null)
                {
                    result.ContactID = caseChanges.CustomerId;
                }
                else
                {
                    result.AccountID = caseChanges.CustomerId;
                }
                await appDbContext.SaveChangesAsync();

                return result;
            }

            return null;
        }
    }
}
