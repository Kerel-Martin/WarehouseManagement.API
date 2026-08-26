using WarehouseManagement.API.Filters;
using MediatR;
using Warehouse.Application.Products.Commands;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.Repositories;

using FluentValidation;

using Warehouse.Application.Common;
using Warehouse.Application.Products.Validators;

using WarehouseManagement.API.Middleware;

using Warehouse.Application.Inventory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateProductHandler).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

builder.Services.AddScoped<IProductRepository, ProductRepository>(); // AddScoped : Whenever a class asks for IProductRepository, create/provide a ProductRepository
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();
builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();

builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ValidateModelAttribute>();
        options.Filters.Add<LogActionFilter>();
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    });


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<InventoryRiskCalculator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseMiddleware<RequestTimingMiddleware>();

app.MapControllers();

app.Run();