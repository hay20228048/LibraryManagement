using Library.Application.Authors;
using Library.Infrastructure;
using Library.Api.Features;
using Library.Application.Books;
using Library.Application.Borrowers;
using Library.Application.Loans;
using Library.Application.Users;


using System.Threading.RateLimiting;
using Library.Api.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Library.Api.Errors;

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

builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddScoped<BorrowBook>();
builder.Services.AddScoped<LoanOperations>();

builder.Services.AddScoped<RegisterUser>();



var encodedSigningKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException("Set Jwt:SigningKey in API user secrets.");

var signingKeyBytes = Convert.FromBase64String(encodedSigningKey);

if (signingKeyBytes.Length < 32)
    throw new InvalidOperationException("Jwt:SigningKey must contain at least 32 bytes.");

var signingKey = new SymmetricSecurityKey(signingKeyBytes);

builder.Services.AddSingleton(signingKey);
builder.Services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();
builder.Services.AddScoped<LoginUser>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            IssuerSigningKey = signingKey,
            ValidIssuer = JwtTokenIssuer.Issuer,
            ValidAudience = JwtTokenIssuer.Audience,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuerSigningKey = true,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("credentials", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 12,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

builder.Services.AddScoped<UserProfiles>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ResourceInUseExceptionHandler>();



var app = builder.Build();
app.UseExceptionHandler();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapGet("/", () => "Hello World!");

app.MapAuthorEndpoints();
app.MapBookEndpoints();
app.MapBorrowerEndpoints();
app.MapLoanEndpoints();
app.MapUserEndpoints();

app.Run();
