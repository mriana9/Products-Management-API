
using ProductsApi.Models;

namespace ProductsApi.Repositories;

public interface IProductRepository
{
    // Get all products
    List<Product> GetAll();

    // Get a product by ID
    Product? GetById(int id);

    // Generate a new incremental ID
    int GenerateId();

    // Add a new product
    void Add(Product product);

    // Update an existing product
    void Update(Product product);

    // Delete a product by ID
    void Delete(int id);
}
