using CRM.Shared;
using CRM.Shared.Customers;
namespace CRM.API.Models
{
	public interface IPhoneNetworkRepository
	{
		Task<PhoneNetwork> GetPhoneNetwork(int Id);
		Task<IEnumerable<PhoneNetwork>> GetAllPhoneNetwork();
		PhoneNetwork Add(PhoneNetwork PhoneNetwork);
		PhoneNetwork Update(PhoneNetwork PhoneNetworkChanges);
		PhoneNetwork Delete(int id);
	}
}
