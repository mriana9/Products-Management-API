namespace ProductsApi.DTOs;

public record UpdateProductDto(
    string Name,
    decimal Price
);