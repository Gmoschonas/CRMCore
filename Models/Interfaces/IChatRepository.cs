using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IChatRepository
    {
        Chat GetChat(int Id);
        Task<IEnumerable<Chat>> GetAllChat();
        Task<IEnumerable<Chat>> GetAllChatByCaseId(Guid Id);
        Chat Create(Chat chat);
        Chat Update(Chat chatChanges);
        Chat Delete(int id);

    }
}
