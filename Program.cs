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

using System.Globalization;
using Microsoft.AspNetCore.Localization;
using WarehouseManagement.API.Swagger;

using Serilog;
using WarehouseManagement.API.Health;
using Hangfire;
using Hangfire.MemoryStorage;
using WarehouseManagement.API.Jobs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHangfire(config =>
    config.UseMemoryStorage());

builder.Services.AddHangfireServer();

builder.Services.AddHealthChecks()
    .AddCheck<ApplicationHealthCheck>("application");

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/warehouse-api-.log",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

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

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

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

builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<CultureHeaderOperationFilter>();
});


builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<InventoryRiskCalculator>();
builder.Services.AddScoped<ProductExpiryJob>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider
        .GetRequiredService<IRecurringJobManager>();

    recurringJobManager.AddOrUpdate<ProductExpiryJob>(
        "product-expiry-check",
        job => job.CheckExpiringProducts(),
        Cron.Daily);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("fr")
};

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

localizationOptions.RequestCultureProviders.Insert(
    0,
    new QueryStringRequestCultureProvider());

app.UseRequestLocalization(localizationOptions);

app.UseHangfireDashboard("/hangfire");

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseMiddleware<RequestTimingMiddleware>();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();