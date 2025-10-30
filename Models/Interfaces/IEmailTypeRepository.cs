using CRM.Shared.Customers;

namespace CRM.API.Models.Interfaces
{
    public interface IEmailTypeRepository
    {
        Task<EmailType> GetEmailType(int Id);
        Task<IEnumerable<EmailType>> GetAllEmailType();
        EmailType Add(EmailType EmailType);
        EmailType Update(EmailType EmailTypeChanges);
        EmailType Delete(int id);
    }
}
