using CRM.Shared;

namespace CRM.API.Models.Interfaces
{
    public interface IShippingMethodCodeRepository
    {
        Task<ShippingMethodCode> GetShippingMethodCode(int Id);
        Task<IEnumerable<ShippingMethodCode>> GetAllShippingMethodCode();
        ShippingMethodCode Add(ShippingMethodCode ShippingMethodCode);
        ShippingMethodCode Update(ShippingMethodCode ShippingMethodCodeChanges);
        ShippingMethodCode Delete(int id);
    }
}
