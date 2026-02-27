using System.Text.Json.Serialization;
using EShop.Application;
using EShop.Persistence;
using EShop.Application.Mappings;
using MediatR;
using EShop.Application.Features.Products.Commands.AddProduct;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(AddProductCommand).Assembly));


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplicationRegister();
builder.Services.AddPersistenceRegister(builder.Configuration);


builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<ShopProfile>();
});

builder.Host.UseDefaultServiceProvider(opt =>
{
    opt.ValidateScopes = true;
    opt.ValidateOnBuild = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();