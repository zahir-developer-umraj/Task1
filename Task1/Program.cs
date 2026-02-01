using Microsoft.EntityFrameworkCore;
using Task1.DBContextClass;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDBContext>(DB =>
    DB.UseSqlServer("Data Source=services.c5s4eao62vc3.ap-south-1.rds.amazonaws.com,1433;Initial Catalog=TaskDB;Persist Security Info=True;User ID=admin;Password=Abcd_1803;Trust Server Certificate=True")
);

// Add services to the container.
builder.Services.AddControllers();

// ✅ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // ✅ Swagger UI
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
