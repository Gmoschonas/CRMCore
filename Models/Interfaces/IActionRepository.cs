using CRM.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using CRM.Shared.ViewModels;

namespace CRM.API.Interfaces
{
    public interface IActionRepository
    {
        Task<CRM.Shared.Action>  GetAction(Guid Id);
        Task<IEnumerable<CRM.Shared.Action>> GetAllAction();
        Task<IEnumerable<CRM.Shared.Action>> GetAllActionsByCaseId(Guid caseId);
        CRM.Shared.Action Add(CRM.Shared.Action action);
        CRM.Shared.Action Update(CRM.Shared.Action actionChanges);
        CRM.Shared.Action Delete(Guid id);

        Task<IEnumerable<LastActionsCloseViewModel>> GetLastActions();

    }
}
