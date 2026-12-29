namespace ProductsApi.DTOs;

public record RegisterDto(
    string UserName,
    string Email,
    string Password
);
