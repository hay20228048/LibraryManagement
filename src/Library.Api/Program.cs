using Library.Application.Authors;
using Library.Infrastructure;
using Library.Api.Features;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Library")
    ?? throw new InvalidOperationException("Set ConnectionStrings:Library.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<CreateAuthor>();
builder.Services.AddScoped<GetAuthorById>();
builder.Services.AddScoped<GetAllAuthors>();
builder.Services.AddScoped<UpdateAuthor>();
builder.Services.AddScoped<DeleteAuthor>(); 
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapAuthorEndpoints();


app.Run();
