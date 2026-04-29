using Microsoft.EntityFrameworkCore;
using MiniErpApi.Models;

var builder = WebApplication.CreateBuilder(args);

// --- SERVICES ---

// Koneksi Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ErpContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(5, 7, 0))));

// Konfigurasi CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Konfigurasi Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Mini ERP API",
        Version = "v1",
        Description = "API Sistem Inventory dan Sales Order"
    });
});

var app = builder.Build();

// --- MIDDLEWARE PIPELINE ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Aktifkan CORS sebelum Authorization
app.UseCors("AllowVueApp");

app.UseAuthorization();

app.MapControllers();

app.Run();