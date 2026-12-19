using Domain.Models.ProductModel;

namespace Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        void Delete(Product product);
        Task SaveChangesAsync();
    }
}
