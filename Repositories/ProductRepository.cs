
using ProductsApi.Models;

namespace ProductsApi.Repositories;

public class ProductRepository : IProductRepository
{
    // In-memory products storage
    private readonly List<Product> products = new()
    {
        new Product(1, "Laptop", 2500m),
        new Product(2, "Mouse", 50m),
        new Product(3, "Keyboard", 120m)
    };

    // Incremental ID generator
    private int _nextId = 4;

    // Get all products
    public List<Product> GetAll()
    {
        return products;
    }

    // Get a product by ID
    public Product? GetById(int id)
    {
        return products.Find(p => p.Id == id);
    }

    // Generate the next available ID
    public int GenerateId()
    {
        return _nextId++;
    }

    // Add a new product
    public void Add(Product product)
    {
        products.Add(product);
    }

    // Update an existing product
    public void Update(Product product)
    {
        var index = products.FindIndex(p => p.Id == product.Id);

        if (index == -1)
        {
            return;
        }

        products[index] = product;
    }

    // Delete a product by ID
    public void Delete(int id)
    {
        var index = products.FindIndex(p => p.Id == id);

        if (index == -1)
        {
            return;
        }

        products.RemoveAt(index);
    }
}
