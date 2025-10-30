using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models
{
    // Repository for managing state codes
    public class StateCodeRepository : IStateCodeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public StateCodeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new state code (not implemented)
        public StateCode Add(StateCode StateCode)
        {
            throw new NotImplementedException();
        }

        // Method to delete a state code by ID (not implemented)
        public StateCode Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all state codes
        public async Task<IEnumerable<StateCode>> GetAllStateCode()
        {
            return await appDbContext.StateCode.ToListAsync();
        }

        // Method to retrieve a state code by ID (not implemented)
        public Task<StateCode> GetStateCode(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update a state code (not implemented)
        public StateCode Update(StateCode StateCodeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
