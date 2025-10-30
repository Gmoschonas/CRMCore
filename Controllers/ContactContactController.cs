using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.Shared;
using CRM.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing contact-to-contact relationships
    [Route("api/[controller]")]
    [ApiController]
    public class ContactContactController : ControllerBase
    {
        private readonly IContactContactRepository contactContactRepository;

        // Constructor injecting contact-to-contact repository
        public ContactContactController(IContactContactRepository contactContactRepository)
        {
            this.contactContactRepository = contactContactRepository;
        }

        // Endpoint for retrieving all contact-to-contact relationships by contact ID
        [Authorize]
        [HttpGet(template: "RelationContactByContactId/{contactId:Guid}")]
        public async Task<IEnumerable<ContactContactViewModel>> GetAllRelationContactByContactId(Guid contactId)
        {
            // Retrieving and returning contact-to-contact relationships
            return await contactContactRepository.GetAllRelationContactByContactId(contactId);
        }

        // Endpoint for creating a new contact-to-contact relationship
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ContactContact>> CreateContactContact(ContactContact contactContact)
        {
            try
            {
                if (contactContact == null)
                    return BadRequest();

                // Adding the contact-to-contact relationship
                var createdContactContact = await contactContactRepository.Add(contactContact);

                // Returning the created contact-to-contact relationship
                return CreatedAtAction(nameof(createdContactContact),
                    new { id = createdContactContact.ContactContactID }, createdContactContact);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new employee record");
            }
        }
    }
}
