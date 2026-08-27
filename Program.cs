using Microsoft.EntityFrameworkCore;
using Uday_Store.Business;
using Uday_Store.Business.Interfaces;
using Uday_Store.DataAdapters;
using Uday_Store.DataAdapters.DAInterfaces;
using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Mapping_Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerDataAdapter, CustomerDataAdapter>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductDataAdapter, ProductDataAdapter>();
builder.Services.AddScoped<IOrderDataAdapter, OrderDataAdapter>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderDetailService, OrderDetailService>();
builder.Services.AddScoped<IOrderDetailDataAdapter, OrderDetailDataAdapter>();
builder.Services.AddScoped<OrderDetailService>();

builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddDbContext<GoodsStoreApiContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBCS"));
});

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
