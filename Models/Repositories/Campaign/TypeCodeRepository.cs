using CRM.API.Models.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models
{
    // Repository for managing type codes
    public class TypeCodeRepository : ITypeCodeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public TypeCodeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new type code (not implemented)
        public CRM.Shared.TypeCode Add(CRM.Shared.TypeCode TypeCode)
        {
            throw new NotImplementedException();
        }

        // Method to delete a type code by ID (not implemented)
        public CRM.Shared.TypeCode Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all type codes
        public async Task<IEnumerable<CRM.Shared.TypeCode>> GetAllTypeCode()
        {
            return await appDbContext.TypeCode.ToListAsync();
        }

        // Method to retrieve a type code by ID (not implemented)
        public Task<CRM.Shared.TypeCode> GetTypeCode(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update a type code (not implemented)
        public CRM.Shared.TypeCode Update(CRM.Shared.TypeCode TypeCodeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
