using Application.Abstraction.IRepositories;
using Domain.Entities.Product;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepo : IProductRepo
{
    private readonly ApplicationDbContext _context;
    public ProductRepo(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task AddProductAsync(Product product, CancellationToken cancellationToken)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public Task DeleteProductAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Product> GetProductByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return product!;
    }
    public Task UpdateProductAsync(int id, Product product)
    {
        throw new NotImplementedException();
    }
    Task<IEnumerable<Product>> IProductRepo.GetAllProductsAsync()
    {
        throw new NotImplementedException();
    }

   
}

