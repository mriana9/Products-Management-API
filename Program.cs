
using Microsoft.EntityFrameworkCore;
using ProductsApi.Data;
using ProductsApi.Repositories;
using ProductsApi.Services;
using Microsoft.AspNetCore.Identity;
using ProductsApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Database Configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=products.db"));

// Identity Configuration
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// JWT Configuration
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT Issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT Audience is missing.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtKey)
            ),

            ValidateLifetime = true
        };
    });

// Authorization Configuration
builder.Services.AddAuthorization();

// Dependency Injection
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ITokenService, TokenService>();

var app = builder.Build();

// Create Roles and Assign Admin
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "Employee", "Customer" };

    // Create roles if they do not exist
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole(role)
            );

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create role: {role}"
                );
            }
        }
    }

    // Find the Admin user
    var adminUser = await userManager.FindByEmailAsync(
        "mariana@example.com"
    );

    if (adminUser is null)
    {
        throw new InvalidOperationException(
            "Admin user was not found."
        );
    }

    // Assign Admin role
    if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        // Remove Customer only if the user has this role
        if (await userManager.IsInRoleAsync(adminUser, "Customer"))
        {
            var removeCustomerResult = await userManager.RemoveFromRoleAsync(
                adminUser,
                "Customer"
            );

            if (!removeCustomerResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not remove Customer role."
                );
            }
        }

        var addAdminResult = await userManager.AddToRoleAsync(
            adminUser,
            "Admin"
        );

        if (!addAdminResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not assign Admin role."
            );
        }
    }
}

// Middleware
app.UseAuthentication();
app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();
