
using Microsoft.AspNetCore.Mvc;
using ProductsApi.DTOs;
using ProductsApi.Services;

namespace ProductsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    // Constructor Injection
    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // GET: api/products
    // Get all products
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    // GET: api/products/{id}
    // Get a product by ID
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _service.GetById(id);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    // POST: api/products
    // Create a new product
    [HttpPost]
    public IActionResult Create(CreateProductDto dto)
    {
        var product = _service.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product
        );
    }

    // PUT: api/products/{id}
    // Update an existing product
    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateProductDto dto)
    {
        var product = _service.Update(id, dto);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    // DELETE: api/products/{id}
    // Delete a product by ID
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _service.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
