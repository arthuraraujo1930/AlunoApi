using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AlunoApi.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AlunoApiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AlunoApiContext") ?? throw new InvalidOperationException("Connection string 'AlunoApiContext' not found.")));

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddCors( option => 
{
    option.AddPolicy("Allowall", builder =>
        {
            builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
        });
    });



var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
