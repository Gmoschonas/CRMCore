using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Activity;
using CRM.Shared;
using CRM.Shared.Campaign;
using CRM.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM.API.Controllers
{
    // Controller for managing phone calls
    [Route("api/[controller]")]
    [ApiController]
    public class PhoneCallController : ControllerBase
    {
        private readonly IPhoneCallRepository phoneCallRepository;

        // Constructor injecting phone call repository
        public PhoneCallController(IPhoneCallRepository phoneCallRepository)
        {
            this.phoneCallRepository = phoneCallRepository;
        }

        // Endpoint for creating a new phone call
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<PhoneCallViewModel>> CreatePhoneCall(PhoneCallViewModel phoneCall)
        {
            try
            {
                if (phoneCall == null)
                    return BadRequest();

                var createdPhoneCall = await phoneCallRepository.AddPhoneCall(phoneCall);

                return Ok(phoneCall);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new employee record");
            }
        }

        // Endpoint for retrieving all phone calls by case ID
        [Authorize]
        [HttpGet("{caseId:Guid}")]
        public async Task<ActionResult> GetAllphoneCallyByCaseId(Guid caseId)
        {
            try
            {
                var result = await phoneCallRepository.GetAllPhoneCallByCaseId(caseId);

                if (result.Any())
                {
                    return Ok(result);
                }

                List<PhoneCall> phoneCall = new List<PhoneCall>(); // Initialize the variable
                return Ok(phoneCall);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }

        // Endpoint for updating a phone call
        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PhoneCall>> UpdatePhoneCall(int id, PhoneCallViewModel phoneCall)
        {
            try
            {
                if (id != phoneCall.PhoneCallID)
                    return BadRequest("PhoneCall ID mismatch");

                var phoneCallToUpdate = await phoneCallRepository.GetPhoneCall(id);

                if (phoneCallToUpdate == null)
                {
                    return NotFound($"PhoneCall with Id = {id} not found");
                }

                return await phoneCallRepository.UpdatePhoneCall(phoneCall);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating Social record");
            }
        }

        // Endpoint for deleting a phone call
        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeletePhoneCall(int id)
        {
            try
            {
                var phoneCallToDelete = await phoneCallRepository.GetPhoneCall(id);

                if (phoneCallToDelete == null)
                {
                    return NotFound($"PhoneCall with Id = {id} not found");
                }

                await phoneCallRepository.DeletePhoneCall(id);

                return Ok($"PhoneCall with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting Email record");
            }
        }
    }
}
