
using ProductsApi.Repositories;
using ProductsApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Register Controllers
builder.Services.AddControllers();

// Register Repository
builder.Services.AddSingleton<IProductRepository, ProductRepository>();

// Register Service
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Map Controller endpoints
app.MapControllers();

app.Run();
