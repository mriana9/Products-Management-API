
using Microsoft.EntityFrameworkCore;
using ProductsApi.Data;
using ProductsApi.Models;

namespace ProductsApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get all products
    public List<Product> GetAll()
    {
        return _context.Products.ToList();
    }

    // Get a product by ID
    public Product? GetById(int id)
    {
        return _context.Products.Find(id);
    }

    // Add a new product
    public void Add(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
    }

    // Update an existing product
    public void Update(Product product)
    {
        _context.Products.Update(product);
        _context.SaveChanges();
    }

    // Delete a product by ID
    public void Delete(int id)
    {
        var product = _context.Products.Find(id);

        if (product is null)
        {
            return;
        }

        _context.Products.Remove(product);
        _context.SaveChanges();
    }
}
