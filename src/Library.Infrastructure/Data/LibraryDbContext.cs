using Library.Domain;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Data;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options)
    : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var author = modelBuilder.Entity<Author>();

        author.Property(a => a.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        author.Property(a => a.ModifiedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    
    
    
    
        var book = modelBuilder.Entity<Book>();

        book.HasOne<Author>()
            .WithMany()
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        book.HasIndex(b => b.Isbn).IsUnique();

        book.Property(b => b.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        book.Property(b => b.ModifiedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            

        var borrower = modelBuilder.Entity<Borrower>();

        borrower.HasIndex(b => b.Email).IsUnique();
        borrower.Property(b => b.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        borrower.Property(b => b.ModifiedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");


    }
}