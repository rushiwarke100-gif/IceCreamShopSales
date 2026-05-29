using IceCreamShopSales;
using IceCreamShopSales.Data;
using IceCreamShopSales.Interfaces;
using IceCreamShopSales.Repository;
using IceCreamShopSales.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ISalesService, SalesService>();

builder.Services.AddScoped<ISalesRepository, SalesRepository>();

builder.Services.AddSingleton<SalesData>();


builder.Services.AddProblemDetails();


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();




builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
