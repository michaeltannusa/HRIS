using HRIS.Application;
using HRIS.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Ini akan men-generate file json OpenAPI di: /openapi/v1.json
    app.MapOpenApi();

    // Ini akan memunculkan interface cakep Scalar untuk test API Anda di: /scalar/v1
    app.MapScalarApiReference();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
