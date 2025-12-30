using Ecomerce.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Ecomerce.Helper;
using Ecomerce.Services;
using Ecomerce.Services.Interfaces;
using Ecomerce.Middleware;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddScoped<JWTGenerate>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true; // disable automatic 400/422
    });


builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
var jwtKey = builder.Configuration["JWT:Key"]
             ?? throw new ArgumentNullException("JWT:Key is missing in configuration");

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["JWT:Issuer"]
                          ?? throw new ArgumentNullException("JWT:Issuer is missing"),
            ValidAudience = builder.Configuration["JWT:Audience"]
                            ?? throw new ArgumentNullException("JWT:Audience is missing"),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

var app = builder.Build();


app.Use(async (context, next) =>
{
    context.Request.EnableBuffering();
    await next();
});


app.UseMiddleware<GlobalResponseMiddleware>();


app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();