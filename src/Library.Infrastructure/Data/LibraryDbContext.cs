using Library.Domain;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Data;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options)
    : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    
    public DbSet<Borrower> Borrowers => Set<Borrower>();

    public DbSet<Loan> Loans => Set<Loan>();

    public DbSet<User> Users => Set<User>();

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




        var loan = modelBuilder.Entity<Loan>();

        loan.HasOne<Book>()
            .WithMany()
            .HasForeignKey(l => l.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        loan.HasOne<Borrower>()
            .WithMany()
            .HasForeignKey(l => l.BorrowerId)
            .OnDelete(DeleteBehavior.Restrict);

        loan.HasIndex(l => l.BookId)
            .HasDatabaseName("IX_Loans_ActiveBook")
            .IsUnique()
            .HasFilter("\"ReturnDate\" IS NULL");

        loan.Property(l => l.ReturnDate).IsConcurrencyToken();

        loan.Property(l => l.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        loan.Property(l => l.ModifiedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

        loan.ToTable("Loans", table => table.HasCheckConstraint(
            "CK_Loans_ReturnDate",
            "\"ReturnDate\" IS NULL OR \"ReturnDate\" >= \"LoanDate\""));


        var user = modelBuilder.Entity<User>();

        user.HasIndex(u => u.Email).IsUnique();
        user.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        user.Property(u => u.ModifiedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            }
}