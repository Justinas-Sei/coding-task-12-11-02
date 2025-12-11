using AtlantisMarketplace.Api.Services;
using AtlantisMarketplace.Domain.DataModels;
using AtlantisMarketplace.Domain.ExternalServices;
using AtlantisMarketplace.Domain.Repositories;
using AtlantisMarketplace.Domain.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AtlantisContext>(options =>
    options.UseInMemoryDatabase("AtlantisDb"));

builder.Services.AddScoped<ItemRepository>();
builder.Services.AddScoped<ItemService>();
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<FakeEmailService>();
builder.Services.AddScoped<FakePayService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddHostedService<OrderBackgroundService>();

builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();