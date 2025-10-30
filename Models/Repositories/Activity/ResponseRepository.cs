using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models
{
    // Repository for managing responses
    public class ResponseRepository : IResponseRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public ResponseRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to retrieve all responses
        public async Task<IEnumerable<Response>> GetResponses()
        {
            // Retrieve all responses asynchronously
            return await appDbContext.Response.ToListAsync();
        }
    }
}
