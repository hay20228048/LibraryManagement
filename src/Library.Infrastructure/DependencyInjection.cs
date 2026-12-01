using Library.Application.Authors;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;
using Library.Application.Books;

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
        
        return services;
    }







}