using CRM.API.Models.Interfaces;
using CRM.Shared;
using CRM.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace CRM.API.Models.Repositories.Activity
{
    // Repository for managing addresses
    public class AddressRepository : IAddressRepository
    {
        private readonly AppDbContext appDbContext;

        // Constructor injecting AppDbContext
        public AddressRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        // Method to add a new address
        public async Task<Address> AddAddress(AddressViewModel address)
        {
            // Create a new Address entity from the provided view model
            Address em = new();
            em.AddressTypeCodeID = address.AddressTypeCodeID;
            em.CreatedBy = address.CreatedBy;
            em.CreatedByDisplayName = address.CreatedBy;
            em.ModifiedByDisplayName = address.CreatedBy;
            em.CreatedOn = DateTime.Now;
            em.ModifiedBy = address.CreatedBy;
            em.ModifiedOn = DateTime.Now;
            em.ContactId = address.ContactId;
            em.AccountId = address.AccountId;
            em.Country = address.Country;
            em.City = address.City;
            em.Town = address.Town;
            em.PostalCode = address.PostalCode;
            em.PostOfficeBox = address.PostOfficeBox;
            em.Street = address.Street;
            em.AddressNumber = address.AddressNumber;
            em.DrivingDirections = address.DrivingDirections;
            em.ShippingMethodCodeID = address.ShippingMethodCodeID ?? 0;

            // Add the new address to the context and save changes
            var result = await appDbContext.Address.AddAsync(em);
            await appDbContext.SaveChangesAsync();
            return result.Entity;
        }

        // Method to delete an address by ID
        public async Task DeleteAddress(int id)
        {
            var result = await appDbContext.Address.FirstOrDefaultAsync(e => e.AddressID == id);

            // If the address is found, remove it from the context and save changes
            if (result != null)
            {
                appDbContext.Address.Remove(result);
                await appDbContext.SaveChangesAsync();
            }
        }

        // Method to retrieve an address by ID
        public async Task<Address> GetAddress(int Id)
        {
            return await appDbContext.Address.Where(e => e.AddressID == Id).FirstOrDefaultAsync();
        }

        // Method to retrieve all addresses associated with a contact or an account
        public async Task<IEnumerable<Address>> GetAllAddressByContactId(Guid contactId, bool IsContact)
        {
            // If the entity is a contact, retrieve all addresses associated with it
            if (IsContact)
            {
                return await appDbContext.Address.Where(e => e.ContactId == contactId).ToListAsync();
            }
            // If the entity is an account, retrieve all addresses associated with it
            else
            {
                return await appDbContext.Address.Where(e => e.AccountId == contactId).ToListAsync();
            }
        }

        // Method to update an existing address
        public async Task<Address> UpdateAddress(AddressViewModel AddressChanges)
        {
            var result = await appDbContext.Address.FirstOrDefaultAsync(e => e.AddressID == AddressChanges.AddressID);

            // If the address is found, update its properties and save changes
            if (result != null)
            {
                result.AddressTypeCodeID = AddressChanges.AddressTypeCodeID;
                result.CreatedBy = AddressChanges.CreatedBy;
                result.CreatedByDisplayName = AddressChanges.CreatedBy;
                result.ModifiedByDisplayName = AddressChanges.CreatedBy;
                result.CreatedOn = DateTime.Now;
                result.ModifiedBy = AddressChanges.CreatedBy;
                result.ModifiedOn = DateTime.Now;
                result.ContactId = AddressChanges.ContactId;
                result.AccountId = AddressChanges.AccountId;
                result.Country = AddressChanges.Country;
                result.City = AddressChanges.City;
                result.Town = AddressChanges.Town;
                result.PostalCode = AddressChanges.PostalCode;
                result.PostOfficeBox = AddressChanges.PostOfficeBox;
                result.Street = AddressChanges.Street;
                result.AddressNumber = AddressChanges.AddressNumber;
                result.DrivingDirections = AddressChanges.DrivingDirections;
                result.ShippingMethodCodeID = AddressChanges.ShippingMethodCodeID ?? 0;

                await appDbContext.SaveChangesAsync();

                return result;
            }
            return null;
        }

        // Method to retrieve all addresses (not implemented yet)
        public Task<IEnumerable<Address>> GetAllAddress()
        {
            throw new NotImplementedException();
        }
    }
}
