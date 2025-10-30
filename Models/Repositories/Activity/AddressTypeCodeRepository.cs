using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models.Repositories.Activity
{
    // Repository implementation for managing address type codes
    public class AddressTypeCodeRepository : IAddressTypeCodeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public AddressTypeCodeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new address type code
        public AddressTypeCode Add(AddressTypeCode AddressTypeCode)
        {
            throw new NotImplementedException();
        }

        // Method to delete an address type code by ID
        public AddressTypeCode Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve an address type code by ID
        public Task<AddressTypeCode> GetAddressTypeCode(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all address type codes
        public async Task<IEnumerable<AddressTypeCode>> GetAllAddressTypeCode()
        {
            return await appDbContext.AddressTypeCode.ToListAsync();
        }

        // Method to update an address type code
        public AddressTypeCode Update(AddressTypeCode AddressTypeCodeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
