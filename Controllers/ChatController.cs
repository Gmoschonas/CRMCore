using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing chat data related to cases
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatRepository chatRepository;

        // Constructor injecting chat repository
        public ChatController(IChatRepository chatRepository)
        {
            this.chatRepository = chatRepository;
        }

        // Endpoint for retrieving all chats related to a specific case
        [Authorize]
        [HttpGet("{caseId:Guid}")]
        public async Task<ActionResult<Chat>> GetAllChatByCaseId(Guid caseId)
        {
            try
            {
                var result = await chatRepository.GetAllChatByCaseId(caseId);

                // Returning the result
                return Ok(result);
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }
    }
}
