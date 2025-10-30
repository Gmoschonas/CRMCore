using CRM.API.Models;
using CRM.API.Models.Interfaces;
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
    // Controller for managing email data
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailRepository emailRepository;

        // Constructor injecting email repository
        public EmailController(IEmailRepository emailRepository)
        {
            this.emailRepository = emailRepository;
        }

        // Endpoint for retrieving all emails associated with a contact
        [Authorize]
        [HttpGet("{contactId:Guid}")]
        public async Task<ActionResult> GetAllEmailByContactId(Guid contactId, bool isContact)
        {
            try
            {
                if (contactId != Guid.Empty)
                {
                    var result = await emailRepository.GetAllEmailByContactId(contactId, isContact);

                    if (result.Any())
                    {
                        return Ok(result);
                    }
                }
                List<Email> email = new List<Email>(); // Initialize the variable
                return Ok(email);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for updating an email record
        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Email>> UpdateEmail(int id, EmailViewModel email)
        {
            try
            {
                if (id != email.EmailID)
                    return BadRequest("Email ID mismatch");

                var emailToUpdate = await emailRepository.GetEmail(id);

                if (emailToUpdate == null)
                {
                    return NotFound($"Email with Id = {id} not found");
                }

                return await emailRepository.UpdateEmail(email);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating Email record");
            }
        }

        // Endpoint for creating a new email record
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Phone>> CreateEmail(EmailViewModel email)
        {
            try
            {
                if (email == null)
                    return BadRequest();

                var createdEmail = await emailRepository.AddEmail(email);

                return CreatedAtAction(nameof(createdEmail),
                    new { id = createdEmail.EmailID }, createdEmail);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new email record");
            }
        }

        // Endpoint for deleting an email record
        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteEmail(int id)
        {
            try
            {
                var emailToDelete = await emailRepository.GetEmail(id);

                if (emailToDelete == null)
                {
                    return NotFound($"Email with Id = {id} not found");
                }

                await emailRepository.DeleteEmail(id);

                return Ok($"Email with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting Email record");
            }
        }
    }
}
