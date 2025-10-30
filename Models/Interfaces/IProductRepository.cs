using CRM.Shared;

namespace CRM.API.Models
{
    public interface IProductRepository
    {
        Task<product> GetProduct(int productId);
        Task<IEnumerable<product>> GetAllProduct();
        Task<product> AddProduct(product product);
        Task<product> UpdateProduct(product productChanges);
        Task DeleteProduct(int productId);
    }
}
