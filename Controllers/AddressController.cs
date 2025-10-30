using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Activity;
using CRM.Shared.ViewModels;
using CRM.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CRM.API.Controllers
{
    // Controller for managing addresses
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddressRepository addressRepository;

        // Constructor injecting address repository
        public AddressController(IAddressRepository addressRepository)
        {
            this.addressRepository = addressRepository;
        }

        // Endpoint for retrieving all addresses by contact ID
        [Authorize]
        [HttpGet("AddressByCustomerId/{contactId:Guid}")]
        public async Task<ActionResult> GetAllAddressByContactId(Guid contactId, bool isContact)
        {
            try
            {
                if (contactId != Guid.Empty)
                {
                    var result = await addressRepository.GetAllAddressByContactId(contactId, isContact);

                    if (result.Any())
                    {
                        return Ok(result);
                    }
                }
                List<Address> address = new List<Address>(); // Initialize the variable
                return Ok(address);
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for creating a new address
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Address>> CreateAddress(AddressViewModel address)
        {
            try
            {
                if (address == null)
                    return BadRequest();

                var createdAddress = await addressRepository.AddAddress(address);

                // Returning the created address with CreatedAtAction status
                return CreatedAtAction(nameof(createdAddress),
                    new { id = createdAddress.AddressID }, createdAddress);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new Address record");
            }
        }

        // Endpoint for deleting an address by ID
        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteAddress(int id)
        {
            try
            {
                var phoneToDelete = await addressRepository.GetAddress(id);

                if (phoneToDelete == null)
                {
                    return NotFound($"Address with Id = {id} not found");
                }

                await addressRepository.DeleteAddress(id);

                // Returning OK status with the deleted address ID
                return Ok($"Address with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting Address record");
            }
        }

        // Endpoint for updating an address
        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Address>> UpdateAddress(int id, AddressViewModel address)
        {
            try
            {
                if (id != address.AddressID)
                    return BadRequest("Address ID mismatch");

                var addressToUpdate = await addressRepository.GetAddress(id);

                if (addressToUpdate == null)
                {
                    return NotFound($"Address with Id = {id} not found");
                }

                // Returning the updated address
                return await addressRepository.UpdateAddress(address);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating Address record");
            }
        }
    }
}
