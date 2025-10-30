using CRM.API.Models.Interfaces;
using CRM.Shared.Customers;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models
{
    // Repository implementation for managing email types
    public class EmailTypeRepository : IEmailTypeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public EmailTypeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add an email type (not implemented)
        public EmailType Add(EmailType EmailType)
        {
            throw new NotImplementedException();
        }

        // Method to delete an email type (not implemented)
        public EmailType Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all email types
        public async Task<IEnumerable<EmailType>> GetAllEmailType()
        {
            return await appDbContext.EmailType.ToListAsync();
        }

        // Method to retrieve an email type by ID (not implemented)
        public Task<EmailType> GetEmailType(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update an email type (not implemented)
        public EmailType Update(EmailType EmailTypeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
