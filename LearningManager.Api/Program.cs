using Microsoft.EntityFrameworkCore;
using LearningManager.Api.Data;
using LearningManager.Api.Repositories;
using LearningManager.Api.Repositories.Interfaces;
using LearningManager.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Repository
builder.Services.AddScoped<ILearningRepo, LearningRepo>();

//Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();


// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

// Endpoints Minimal API
app.MapLearningEndpoints();

app.Run();
