using SmartHome.Repositories;
using SmartHome.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

#if DEBUG
builder.Services.AddSingleton<IDeviceRepository, ListDeviceRepository>();
Console.WriteLine("РЕЖИМ DEBUG: ВИКОРИСТОВУЄМО LIST");
#else
#endif

builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen();
var app = builder.Build();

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
