
using Microsoft.AspNetCore.Mvc;
using ProductsApi.DTOs;
using ProductsApi.Services;
using Microsoft.AspNetCore.Authorization;


namespace ProductsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController(IProductService service) : ControllerBase
{
    // GET: api/products
    // Get all products
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(service.GetAll());
    }

    // GET: api/products/{id}
    // Get a product by ID
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = service.GetById(id);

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
        var product = service.Create(dto);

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
        var product = service.Update(id, dto);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    // DELETE: api/products/{id}
    // Delete a product by ID
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = service.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
