using CRM.Shared;
using CRM.Shared.Campaign;
using CRM.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM.API.Models
{
    public interface ICaseRepository
    {
        Task<Case> GetCaseById(Guid caseId);
        Task<IEnumerable<ListCasesViewModel>> GetCases();
        Task<IEnumerable<Case>> GetCaseByCustomerId(Guid customerId, bool isContact);
        Task<Case> GetCaseByEmail(string email);
        Task<Case> AddCase(Case caseNew);
        Task<Case> UpdateCase(CasesViewModel caseChanges);
        Task DeleteCase(Guid caseId);

        Task<IEnumerable<CaseSumStatusCodeViewModel>> GetCasesSumStatusCode();
        Task<IEnumerable<CasesOpenCloseViewModel>> GetCasesOpenClose();
        Task<CasesActionsSummaryViewModel> GetCasesActionsSummary();

    }
}
