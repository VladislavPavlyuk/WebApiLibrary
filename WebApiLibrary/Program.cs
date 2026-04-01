using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebApiLibrary.Data;
using WebApiLibrary.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("WebApiLibraryContext")
    ?? throw new InvalidOperationException("Connection string 'WebApiLibraryContext' not found.");

builder.Services.AddDbContext<WebApiLibraryContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        // enable transient fault handling for Azure SQL
        sqlOptions.EnableRetryOnFailure();
    }));

// Use MVC controllers with views so your existing Controllers (returning Views) are routed.
builder.Services.AddControllersWithViews();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/*
 * Dependency Injection (DI) lifetimes:
 * - Transient: A new instance is provided every time it is requested. Use for lightweight, stateless services.
 * - Scoped: A new instance is created once per request. Use for services that should be shared within a single request but not across requests.
 * - Singleton: A single instance is created and shared throughout the application's lifetime. Use for services that maintain state or are expensive to create.

builder.Services.AddTransient(Book);
builder.Services.AddSingleton(Book);
builder.Services.AddScoped(Book);
*/

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Map conventional controllers (your `BooksController` uses views and conventional routes)
app.MapDefaultControllerRoute();

app.Run();
