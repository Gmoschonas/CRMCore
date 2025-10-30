using CRM.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using CRM.Shared.ViewModels;

namespace CRM.API.Models
{
    public interface IPhoneCallRepository
    {
        Task<PhoneCall> GetPhoneCall(int Id);
        Task<IEnumerable<PhoneCall>> GetAllPhoneCall();
        Task<IEnumerable<PhoneCall>> GetAllPhoneCallByCaseId(Guid caseId);
        
        Task<PhoneCallViewModel> AddPhoneCall(PhoneCallViewModel phoneCall);
        Task<PhoneCall> UpdatePhoneCall(PhoneCallViewModel phoneCallChanges);
        Task DeletePhoneCall(int id);
    }
}
