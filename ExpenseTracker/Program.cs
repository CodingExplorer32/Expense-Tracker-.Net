using AutoMapper;
using ExpenseTracker.Controllers;
using ExpenseTracker.Domain.Contracts;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Exceptions;
using ExpenseTracker.Extensions;
using ExpenseTracker.Infrastructure.FluentValidator;
using ExpenseTracker.Infrastructure.Mapper;
using ExpenseTracker.Repository;
using ExpenseTracker.Services.ExpenseService;
using ExpenseTracker.Services.UserService;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Sieve.Services;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Add services to the DI container
builder.Services.AddControllers()
       .AddApplicationPart(typeof(UserController).Assembly);




// Fluent Validation
builder.Services.AddValidatorsFromAssemblyContaining<ExpenseFluentValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserFluentValidation>();

// Exception Handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// CORS & JWT & Identity
builder.Services.ConfigureCors();
builder.Services.ConfigureJwtAuthentication(builder.Configuration);
builder.Services.ConfigureIdentity();

// DbContext
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Repositories & Services
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<SieveProcessor>();
builder.Services.AddScoped<ITokenService, TokenService>();

// HTTP Context Accessor
builder.Services.AddHttpContextAccessor();

// Logging
builder.Services.AddLogging();

var app = builder.Build();



if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("CorsPolicy");        
app.UseAuthentication();          
app.UseAuthorization();


app.Use(async (context, next) =>
{
    await next();

    if (context.Response.StatusCode == 302 && context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.StatusCode = 401; 
        context.Response.Headers.Location = "";
    }
});

app.MapControllers();

app.Run();
