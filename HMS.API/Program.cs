
using HMS.Application.Interfaces;
using HMS.Application.Services;
using HMS.Infrastructure.Data;
using HMS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite DbContext
builder.Services.AddDbContext<HmsDbContext>(options =>
    options.UseSqlite("Data Source=hms.db"));

// DI registrations
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<PatientService>();

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
