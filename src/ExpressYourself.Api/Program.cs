using ExpressYourself.Api.Middleware;
using ExpressYourself.Application;
using ExpressYourself.Infrastructure;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();                      
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

builder.Services.AddDbContext<ExpressYourselfDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opt =>
        opt.SwaggerEndpoint("/openapi/v1.json", "ExpressYourself API"));
}

app.UseMiddleware<ExceptionHandlingMiddleware>();    

app.MapControllers();                                 

app.Run();

public partial class Program;