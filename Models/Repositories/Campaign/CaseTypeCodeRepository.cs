using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models.Repositories
{
    // Repository for managing case type codes
    public class CaseTypeCodeRepository : ICaseTypeCodeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public CaseTypeCodeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new case type code (not implemented)
        public CaseTypeCode Add(CaseTypeCode CaseTypeCode)
        {
            throw new NotImplementedException();
        }

        // Method to delete a case type code by ID (not implemented)
        public CaseTypeCode Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all case type codes
        public async Task<IEnumerable<CaseTypeCode>> GetAllCaseTypeCode()
        {
            return await appDbContext.CaseTypeCode.ToListAsync();
        }

        // Method to retrieve a case type code by ID (not implemented)
        public Task<CaseTypeCode> GetCaseTypeCode(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update a case type code (not implemented)
        public CaseTypeCode Update(CaseTypeCode CaseTypeCodeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
