using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Data;
using PruebaTecnica.Repository;
using PruebaTecnica.Repository.IRepositorys;
var builder = WebApplication.CreateBuilder(args);
var conectionsString = builder.Configuration.GetConnectionString("ConexionSqlServer");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conectionsString));

builder.Services.AddScoped<IPaisRepository, PaisRepository>();
builder.Services.AddScoped<IDeportistasRepository, DeportistaRepository>();
builder.Services.AddScoped<IIntentosRepository, IntentosRepository>();
builder.Services.AddAutoMapper(typeof(Program));
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
