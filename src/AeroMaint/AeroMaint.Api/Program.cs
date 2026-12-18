using AeroMaint.Api.Middlewares;
using AeroMaint.Application.Abstractions.Repositories;
using AeroMaint.Application.Commands.Aircraft.Handlers;
using AeroMaint.Application.Commands.MaintenanceOrders.CreateMaintenanceOrder;
using AeroMaint.Application.Queries.Aircraft.Handlers;
using AeroMaint.Application.Queries.MaintenanceOrders.GetMaintenanceOrder;
using AeroMaint.Infrastructure.Persistence.Context;
using AeroMaint.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
        options.UseNpgsql(
            builder.Configuration.GetConnectionString(
                "DefaultConnection")));

// Add services to the container.
builder.Services.AddScoped<
    IAircraftRepository,
    AircraftRepository>();

builder.Services.AddScoped<
    CreateAircraftCommandHandler>();

builder.Services.AddScoped<
    GetAircraftByIdQueryHandler>();

builder.Services.AddScoped<
    UpdateAircraftModelCommandHandler>();

builder.Services.AddScoped<
    IMaintenanceOrderRepository,
    MaintenanceOrderRepository>();

builder.Services.AddScoped<
    CreateMaintenanceOrderCommandHandler>();

builder.Services.AddScoped<
    GetMaintenanceOrderByIdQueryHandler>();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
