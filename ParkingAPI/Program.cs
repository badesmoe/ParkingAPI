using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.Hubs;
using ParkingAPI.Models;
using ParkingAPI.Repositories;
using ParkingAPI.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddCors(o => o.AddPolicy("vue", p => p
        .WithOrigins("https://zpark.tinysoft.dk")
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()));

builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddDbContext<ParkingDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
builder.Services.AddScoped<CarDbRepository>();
builder.Services.AddScoped<ParkingDbRepository>();
builder.Services.AddScoped<ParkingService>();
builder.Services.AddScoped<ImageStorage>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("vue");
app.MapHub<NotificationHub>("/hubs/notificationHub");
app.UseAuthorization();

app.MapControllers();

app.Run();
