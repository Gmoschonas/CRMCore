using CRM.API.Models;
using CRM.API.Models.Repositories.Customer;
using CRM.Shared;
using CRM.Shared.Campaign;
using CRM.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM.API.Controllers
{
    // Controller for managing contacts
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactRepository contactRepository;

        // Constructor injecting contact repository
        public ContactController(IContactRepository contactRepository)
        {
            this.contactRepository = contactRepository;
        }

        // Endpoint for retrieving a contact by ID
        [Authorize]
        [HttpGet("{contactId:Guid}")]
        public async Task<ActionResult<Contact>> GetContactByContactID(Guid contactId)
        {
            try
            {
                // Retrieve the contact asynchronously
                var result = await contactRepository.GetContactByContactID(contactId);

                // If the contact is not found, return NotFound
                if (result == null)
                {
                    return NotFound();
                }

                // Return the retrieved contact
                return result;
            }
            catch (Exception)
            {
                // Handle internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }

        // Endpoint for retrieving all contacts
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<CustomerViewModel>> GetContacts()
        {
            try
            {
                // Retrieve all contacts asynchronously
                var contacts = await contactRepository.GetAllContact();

                // Map the contacts to CustomerViewModel
                var allContacts = contacts.Select(contact => new CustomerViewModel
                {
                    CustomerID = contact.ContactId,
                    FullName = $"{contact.FirstName} {contact.LastName}",
                    AFM = contact.AFM,
                    CustomerType = "Contact",
                    ADT = contact.ADT,
                    CustomerNumber = contact.ContactNumber,
                });

                // Retrieve all accounts asynchronously
                var accounts = await contactRepository.GetAllAccount();

                // Map the accounts to CustomerViewModel
                var allAccounts = accounts.Select(account => new CustomerViewModel
                {
                    CustomerID = account.AccountID,
                    FullName = account.Name,
                    AFM = account.AFM,
                    CustomerType = "Company",
                    CustomerNumber = account.AccountNumber,
                });

                // Combine the lists of contacts and accounts into a single list
                var unionedList = allContacts.Concat(allAccounts).ToList();

                // Return the combined list
                return Ok(unionedList);
            }
            catch (Exception)
            {
                // Handle internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }

        // Endpoint for creating a new contact
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Contact>> CreateContact(Contact contact)
        {
            try
            {
                // Check if the contact object is null
                if (contact == null)
                    return BadRequest();

                // Add the contact
                var createdContact = await contactRepository.Add(contact);

                // Return the created contact
                return CreatedAtAction(nameof(createdContact),
                    new { id = createdContact.ContactId }, createdContact);
            }
            catch (Exception ex)
            {
                // Handle internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new Contact record");
            }
        }

        // Endpoint for updating an existing contact
        [Authorize]
        [HttpPut("{id:Guid}")]
        public async Task<ActionResult<Contact>> UpdateContact(Guid id, Contact contact)
        {
            try
            {
                // Check if the provided contact ID matches the route parameter ID
                if (id != contact.ContactId)
                    return BadRequest("contact ID mismatch");

                // Retrieve the contact to update
                var contactToUpdate = await contactRepository.GetContactByContactID(id);

                // If the contact to update is not found, return NotFound
                if (contactToUpdate == null)
                {
                    return NotFound($"contact with Id = {id} not found");
                }

                // Update the contact and return the updated contact
                return await contactRepository.Update(contact);
            }
            catch (Exception ex)
            {
                // Handle internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating contact record");
            }
        }

        // Endpoint for deleting a contact
        [Authorize]
        [HttpDelete("{id:Guid}")]
        public async Task<ActionResult> DeleteContact(Guid id)
        {
            try
            {
                // Retrieve the contact to delete
                var contactToDelete = await contactRepository.GetContactByContactID(id);

                // If the contact to delete is not found, return NotFound
                if (contactToDelete == null)
                {
                    return NotFound($"contact with Id = {id} not found");
                }

                // Delete the contact and return OK
                await contactRepository.Delete(id);

                return Ok($"contact with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                // Handle internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting contact record");
            }
        }
    }
}
