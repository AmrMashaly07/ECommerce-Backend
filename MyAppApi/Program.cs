using Application;
using Infrastructure;
using MyAppApi.Middelwares;
using Scalar.AspNetCore;
using Serilog;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddApplication();  
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Host.UseSerilog((context, configration) =>
configration.ReadFrom.Configuration(context.Configuration));
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseMiddleware<GlobalExceptionHandlermiddelware>();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();



app.MapControllers();

app.Run();
