using Models;
using Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar BtgOAuthSettings
builder.Services.Configure<BtgOAuthSettings>(builder.Configuration.GetSection("BtgOAuth"));

// Registrar HttpClient e BtgOAuthService
builder.Services.AddHttpClient<IBtgOAuthService, BtgOAuthService>();

// Registrar HttpClient e BtgBankingService
builder.Services.AddHttpClient<IBtgBankingService, BtgBankingService>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
