using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models
{
    // Repository for managing shipping method codes
    public class ShippingMethodCodeRepository : IShippingMethodCodeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public ShippingMethodCodeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new shipping method code
        public ShippingMethodCode Add(ShippingMethodCode ShippingMethodCode)
        {
            // This method is not implemented
            throw new NotImplementedException();
        }

        // Method to delete a shipping method code
        public ShippingMethodCode Delete(int id)
        {
            // This method is not implemented
            throw new NotImplementedException();
        }

        // Method to retrieve all shipping method codes
        public async Task<IEnumerable<ShippingMethodCode>> GetAllShippingMethodCode()
        {
            // Retrieve all shipping method codes asynchronously
            return await appDbContext.ShippingMethodCode.ToListAsync();
        }

        // Method to retrieve a specific shipping method code by ID
        public Task<ShippingMethodCode> GetShippingMethodCode(int Id)
        {
            // This method is not implemented
            throw new NotImplementedException();
        }

        // Method to update a shipping method code
        public ShippingMethodCode Update(ShippingMethodCode ShippingMethodCodeChanges)
        {
            // This method is not implemented
            throw new NotImplementedException();
        }
    }
}
