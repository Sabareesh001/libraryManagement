using LibraryManagement.Data;
using LibraryManagement.Middleware;
using LibraryManagement.Models;
using LibraryManagement.Repositories;
using LibraryManagement.Services;
using LibraryManagement.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<DataBaseContext>();

// Register Services
builder.Services.AddScoped<IService<Book>, BookService>();
builder.Services.AddScoped<IService<Member>, MemberService>();

// Register Repositories
builder.Services.AddScoped<IRepository<Book>, BookRepository>();
builder.Services.AddScoped<IRepository<Member>, MemberRepository>();

// Register Validators
builder.Services.AddScoped<BookValidator>();
builder.Services.AddScoped<MemberValidator>();

var app = builder.Build();

// Add global exception handler middleware
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(options =>
        {
            options.DocumentPath = "/openapi/v1.json";
        });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

