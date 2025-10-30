using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.EntityFrameworkCore;

namespace CRM.API.Models.Repositories.Activity
{
    // Repository implementation for managing chat data
    public class ChatRepository : IChatRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public ChatRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to create a new chat
        public Chat Create(Chat chat)
        {
            throw new NotImplementedException();
        }

        // Method to delete a chat by ID
        public Chat Delete(int id)
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all chats
        public Task<IEnumerable<Chat>> GetAllChat()
        {
            throw new NotImplementedException();
        }

        // Method to retrieve all chats by case ID
        public async Task<IEnumerable<Chat>> GetAllChatByCaseId(Guid Id)
        {
            // Return all chats related to a specific case ID
            return await appDbContext.Chats.ToListAsync();
        }

        // Method to retrieve a chat by ID
        public Chat GetChat(int Id)
        {
            throw new NotImplementedException();
        }

        // Method to update a chat
        public Chat Update(Chat chatChanges)
        {
            throw new NotImplementedException();
        }
    }
}
