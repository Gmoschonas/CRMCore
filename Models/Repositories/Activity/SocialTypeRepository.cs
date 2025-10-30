using CRM.API.Models.Interfaces;
using CRM.Shared.Customers;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models
{
    // Repository for managing social types
    public class SocialTypeRepository : ISocialTypeRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public SocialTypeRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new social type (not implemented)
        public SocialType Add(SocialType SocialType)
        {
            throw new NotImplementedException();
        }

        // Method to delete a social type by ID (not implemented)
        public SocialType Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all social types
        public async Task<IEnumerable<SocialType>> GetAllSocialType()
        {
            return await appDbContext.SocialType.ToListAsync();
        }

        // Method to retrieve a specific social type by ID (not implemented)
        public Task<SocialType> GetSocialType(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update a social type (not implemented)
        public SocialType Update(SocialType SocialTypeChanges)
        {
            throw new NotImplementedException();
        }
    }
}
