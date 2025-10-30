using CRM.API.Models;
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
    // Controller for managing phones
    [Route("api/[controller]")]
    [ApiController]
    public class PhoneController : ControllerBase
    {
        private readonly IPhoneRepository phoneRepository;

        // Constructor injecting phone repository
        public PhoneController(IPhoneRepository phoneRepository)
        {
            this.phoneRepository = phoneRepository;
        }

        // Endpoint for retrieving all phones by contact ID
        [Authorize]
        [HttpGet(template: "{contactId:Guid}")]
        public async Task<ActionResult> GetAllPhoneByContactId(Guid contactId, bool isContact)
        {
            try
            {
                if (contactId != Guid.Empty)
                {
                    var result = await phoneRepository.GetAllPhoneByContactId(contactId, isContact);

                    if (result.Any())
                    {
                        return Ok(result);
                    }
                }
                List<Phone> phone = new List<Phone>(); // Initialize the variable
                return Ok(phone);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }

        // Endpoint for creating a new phone
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Phone>> CreatePhone(PhoneViewModel phone)
        {
            try
            {
                if (phone == null)
                    return BadRequest();

                var createdPhone = await phoneRepository.AddPhone(phone);

                return CreatedAtAction(nameof(createdPhone),
                    new { id = createdPhone.PhoneID }, createdPhone);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new employee record");
            }
        }

        // Endpoint for updating a phone
        [Authorize]
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Phone>> UpdatePhone(Guid id, PhoneViewModel phone)
        {
            try
            {
                if (id != phone.PhoneID)
                    return BadRequest("Phone ID mismatch");

                var phoneToUpdate = await phoneRepository.GetPhone(id);

                if (phoneToUpdate == null)
                {
                    return NotFound($"Phone with Id = {id} not found");
                }

                return await phoneRepository.UpdatePhone(phone);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating employee record");
            }
        }

        // Endpoint for deleting a phone
        [Authorize]
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> DeletePhone(Guid id)
        {
            try
            {
                var phoneToDelete = await phoneRepository.GetPhone(id);

                if (phoneToDelete == null)
                {
                    return NotFound($"Phone with Id = {id} not found");
                }

                await phoneRepository.DeletePhone(id);

                return Ok($"Phone with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting Phone record");
            }
        }
    }
}
