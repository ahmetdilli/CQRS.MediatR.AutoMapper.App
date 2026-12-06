using CQRS.Infrastruc.Persistence;
using CQRS.MediatR.AutoMapper.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddApplicationServices();
builder.Services.AddPersistenceInfrastructure();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(app =>
    {
        app.SwaggerEndpoint("/swagger/v1/swagger.json", "CQRS.MediatR.AutoMapper.API v1");
        app.RoutePrefix = "swagger"; // Set Swagger UI at the root URL
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
