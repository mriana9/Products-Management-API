namespace ProductsApi.DTOs;

public record CreateProductDto(
    string Name,
    decimal Price
);
