using Domain.Entities.Product;

namespace Application.Abstraction.IRepositories
{
    public interface IProductRepo
    {
      Task<Product> GetProductByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task AddProductAsync(Product product, CancellationToken cancellationToken);
    Task UpdateProductAsync(int id, Product product);
    Task DeleteProductAsync(int id);
    }
}
