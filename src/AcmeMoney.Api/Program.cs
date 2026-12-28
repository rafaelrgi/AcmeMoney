using AcmeMoney.Api.Endpoints;
using AcmeMoney.Application.Interfaces;
using AcmeMoney.Application.Services;
using AcmeMoney.Domain.Interfaces;
using AcmeMoney.Infra;
using AcmeMoney.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connStr = builder.Configuration.GetConnectionString("DefaultConnection") ??
              throw new InvalidOperationException("DefaultConnection missing");

builder.Services.AddDbContext<Db>(options => options.UseNpgsql(connStr));

// Application
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserAppService, UserAppService>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IAssetAppService, AssetAppService>();
builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
builder.Services.AddScoped<IPortfolioAppService, PortfolioAppService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.MapGet("/", () => "Hello there!").WithName("Home");

app.MapUserEndpoints();
app.MapAssetEndpoints();
app.MapPortfolioEndpoints();

app.Run();

public partial class Program { }
