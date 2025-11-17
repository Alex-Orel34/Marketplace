using ProductService.Models;

namespace ProductService.Services;

public class ProductService : IProductService
{
    public Task<List<Product>> GetAllProductsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Product> CreateProductAsync(CreateProductRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<Product?> UpdateProductAsync(int id, UpdateProductRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteProductAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Product>> GetProductsByCategoryAsync(string category)
    {
        throw new NotImplementedException();
    }
}

