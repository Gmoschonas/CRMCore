using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Activity;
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
    [Route("api/[controller]")]
    [ApiController]
    public class SocialController : ControllerBase
    {
        private readonly ISocialRepository socialRepository;

        public SocialController(ISocialRepository socialRepository)
        {
            this.socialRepository = socialRepository;
        }
        [Authorize]
        [HttpGet("{contactId:Guid}")]
        public async Task<ActionResult> GetAllSocialByContactId(Guid contactId, bool isContact)
        {
            try
            {
                if (contactId != Guid.Empty)
                {
                    var result = await socialRepository.GetAllSocialByContactId(contactId, isContact);

                    if (result.Any())
                    {
                        return Ok(result);
                    }
                }
                List<Social> social = new List<Social>(); // Initialize the variable
                return Ok(social);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }


        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Social>> UpdateSocial(int id, SocialViewModel social)
        {
            try
            {
                if (id != social.SocialID)
                    return BadRequest("Social ID mismatch");

                var socialToUpdate = await socialRepository.GetSocial(id);

                if (socialToUpdate == null)
                {
                    return NotFound($"Social with Id = {id} not found");
                }






                return await socialRepository.UpdateSocial(social);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating Social record");
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Social>> CreateSocial(SocialViewModel social)
        {
            try
            {
                if (social == null)
                    return BadRequest();

                //var emp = await phoneRepository.GetEmployeeByEmail(phone.Email);

                //if (emp != null)
                //{
                //    ModelState.AddModelError("Email", "Employee email already in use");
                //    return BadRequest(ModelState);
                //}

                var createdSocial = await socialRepository.AddSocial(social);

                return CreatedAtAction(nameof(createdSocial),
                    new { id = createdSocial.SocialID }, createdSocial);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new social record");
            }
        }


        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteSocial(int id)
        {
            try
            {
                var socialToDelete = await socialRepository.GetSocial(id);


                if (socialToDelete == null)
                {
                    return NotFound($"Social with Id = {id} not found");
                }

                await socialRepository.DeleteSocial(id);

                return Ok($"Social with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting Social record");
            }
        }


    }
}
