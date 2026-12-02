using Library.Application.Authors;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;
using Library.Application.Books;
using Library.Application.Borrowers;
using Library.Application.Loans;
using Library.Application.Users;
using Library.Infrastructure.Security;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<LibraryDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IAuthorRepository, EfAuthorRepository>();
        services.AddScoped<IBookRepository, EfBookRepository>();
        services.AddScoped<IBorrowerRepository, EfBorrowerRepository>();
        services.AddScoped<ILoanRepository, EfLoanRepository>();
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        return services;
    }







}