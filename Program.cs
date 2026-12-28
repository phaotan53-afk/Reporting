
using Microsoft.EntityFrameworkCore;
using Reporting.API.Data;
using Reporting.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ReportingDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Kết nối Order Management Service - TH4
builder.Services.AddHttpClient<OrderManagementClient>(client =>
{
    var baseUrl = builder.Configuration[
        "Services:OrderManagement:BaseUrl"
    ];

    client.BaseAddress = new Uri(baseUrl!);
});

// Kết nối Product Service - TH3
builder.Services.AddHttpClient<ProductServiceClient>(client =>
{
    var baseUrl = builder.Configuration[
        "Services:Product:BaseUrl"
    ];

    client.BaseAddress = new Uri(baseUrl!);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");

app.MapControllers();

app.Run("http://localhost:5003");
