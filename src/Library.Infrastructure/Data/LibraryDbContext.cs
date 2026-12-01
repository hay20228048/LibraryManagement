using Library.Domain;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Data;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options)
    : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var author = modelBuilder.Entity<Author>();

        author.Property(a => a.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        author.Property(a => a.ModifiedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}