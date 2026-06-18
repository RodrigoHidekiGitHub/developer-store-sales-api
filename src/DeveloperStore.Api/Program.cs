using DeveloperStore.Application.Sales.Services;
using DeveloperStore.Domain.Sales;
using DeveloperStore.Infrastructure.Sales;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ISaleRepository, InMemorySaleRepository>();
builder.Services.AddScoped<ISaleService, SaleService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger"));

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

public partial class Program { }