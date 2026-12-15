
using ProductsApi.DTOs;

namespace ProductsApi.Services;

public interface IProductService
{
    List<ProductDto> GetAll();

    ProductDto? GetById(int id);

    ProductDto Create(CreateProductDto dto);

    ProductDto? Update(int id, UpdateProductDto dto);

    bool Delete(int id);
}
