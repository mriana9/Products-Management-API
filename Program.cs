var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Products data
var products = new List<Product>
{
    new Product(1, "Laptop", 3500m),
    new Product(2, "Mouse", 150m),
    new Product(3, "Keyboard", 120m)
};

// GET: Get all products
app.MapGet("/products", () =>
{
    return products;
});

// GET: Get a product by ID
app.MapGet("/products/{id}", (int id) =>
{
    var index = products.FindIndex(p => p.Id == id);

    if (index == -1)
    {
        return Results.NotFound();
    }

    return Results.Ok(products[index]);
});

// POST: Add a new product
app.MapPost("/products", (Product product) =>
{
    products.Add(product);

    return Results.Created(
        $"/products/{product.Id}",
        product
    );
});

// PUT: Update a product
app.MapPut("/products/{id}", (int id, Product updatedProduct) =>
{
    var index = products.FindIndex(p => p.Id == id);

    if (index == -1)
    {
        return Results.NotFound();
    }

    products[index] = new Product(
        id,
        updatedProduct.Name,
        updatedProduct.Price
    );

    return Results.Ok(products[index]);
});

// DELETE: Delete a product by ID
app.MapDelete("/products/{id}", (int id) =>
{
    var index = products.FindIndex(p => p.Id == id);

    if (index == -1)
    {
        return Results.NotFound();
    }

    products.RemoveAt(index);
    return Results.NoContent();
});

app.Run();
record Product(int Id, string Name, decimal Price);