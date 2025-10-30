using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models.Repositories
{
    // Repository for managing case origin codes
    public class CaseOriginCodeRepository : ICaseOriginCodeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public CaseOriginCodeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new case origin code
        public CaseOriginCode Add(CaseOriginCode CaseOriginCode)
        {
            throw new NotImplementedException();
        }

        // Method to delete a case origin code by ID
        public CaseOriginCode Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all case origin codes
        public async Task<IEnumerable<CaseOriginCode>> GetAllCaseOriginCode()
        {
            return await appDbContext.CaseOriginCode.ToListAsync();
        }

        // Method to retrieve a specific case origin code by ID
        public Task<CaseOriginCode> GetCaseOriginCode(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update a case origin code
        public CaseOriginCode Update(CaseOriginCode CaseOriginCodeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
