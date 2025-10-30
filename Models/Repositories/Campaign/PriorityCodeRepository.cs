using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models.Repositories
{
    // Repository for managing priority codes
    public class PriorityCodeRepository : IPriorityCodeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public PriorityCodeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new priority code (not implemented)
        public PriorityCode Add(PriorityCode PriorityCode)
        {
            throw new NotImplementedException();
        }

        // Method to delete a priority code by ID (not implemented)
        public PriorityCode Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all priority codes
        public async Task<IEnumerable<PriorityCode>> GetAllPriorityCode()
        {
            return await appDbContext.PriorityCode.ToListAsync();
        }

        // Method to retrieve a priority code by ID (not implemented)
        public Task<PriorityCode> GetPriorityCode(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update a priority code (not implemented)
        public PriorityCode Update(PriorityCode PriorityCodeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
