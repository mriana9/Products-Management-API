
using ProductsApi.DTOs;
using ProductsApi.Models;
using ProductsApi.Repositories;

namespace ProductsApi.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    // Get all products
    public List<ProductDto> GetAll()
    {
        return _repository.GetAll()
            .Select(p => new ProductDto(p.Id, p.Name, p.Price))
            .ToList();
    }

    // Get a product by ID
    public ProductDto? GetById(int id)
    {
        var product = _repository.GetById(id);

        if (product is null)
        {
            return null;
        }

        return new ProductDto(product.Id, product.Name, product.Price);
    }

    // Create a new product
    public ProductDto Create(CreateProductDto dto)
    {
        var products = _repository.GetAll();

        var newId = products.Count == 0
            ? 1
            : products.Max(p => p.Id) + 1;

        var product = new Product(
            newId,
            dto.Name,
            dto.Price
        );

        _repository.Add(product);

        return new ProductDto(product.Id, product.Name, product.Price);
    }

    // Update an existing product
    public ProductDto? Update(int id, UpdateProductDto dto)
    {
        var product = _repository.GetById(id);

        if (product is null)
        {
            return null;
        }

        var updatedProduct = new Product(
            id,
            dto.Name,
            dto.Price
        );

        _repository.Update(updatedProduct);

        return new ProductDto(
            updatedProduct.Id,
            updatedProduct.Name,
            updatedProduct.Price
        );
    }

    // Delete a product by ID
    public bool Delete(int id)
    {
        var product = _repository.GetById(id);

        if (product is null)
        {
            return false;
        }

        _repository.Delete(id);

        return true;
    }
}
