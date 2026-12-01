using Library.Application.Authors;
using Library.Infrastructure;
using Library.Api.Features;
using Library.Application.Books;
using Library.Application.Borrowers;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Library")
    ?? throw new InvalidOperationException("Set ConnectionStrings:Library.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<CreateAuthor>();
builder.Services.AddScoped<GetAuthorById>();
builder.Services.AddScoped<GetAllAuthors>();
builder.Services.AddScoped<UpdateAuthor>();
builder.Services.AddScoped<DeleteAuthor>();

builder.Services.AddScoped<CreateBook>();
builder.Services.AddScoped<GetBookById>();
builder.Services.AddScoped<GetAllBooks>();
builder.Services.AddScoped<UpdateBook>();
builder.Services.AddScoped<DeleteBook>();


builder.Services.AddScoped<CreateBorrower>();
builder.Services.AddScoped<BorrowerQueries>();
builder.Services.AddScoped<BorrowerCommands>();


var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapAuthorEndpoints();
app.MapBookEndpoints();
app.MapBorrowerEndpoints();

app.Run();
