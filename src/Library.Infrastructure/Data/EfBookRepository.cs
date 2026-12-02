using Library.Application.Books;
using Library.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Library.Infrastructure.Data;

public sealed class EfBookRepository(LibraryDbContext db) : IBookRepository
{


public Task<SaveBookStatus> AddAsync(
    Book book, CancellationToken cancellationToken)
{
    db.Books.Add(book);
    return SaveAsync(cancellationToken);
}


public async Task<SaveBookStatus> SaveAsync(CancellationToken cancellationToken)
{
    try
    {
        await db.SaveChangesAsync(cancellationToken);
        return SaveBookStatus.Saved;
    }
        
        catch (DbUpdateConcurrencyException)
        {
        return SaveBookStatus.BookNotFound;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Books_Isbn" })
        {
            return SaveBookStatus.DuplicateIsbn;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.ForeignKeyViolation, ConstraintName: "FK_Books_Authors_AuthorId" })
        {
            return SaveBookStatus.AuthorNotFound;
        }
        
    }
    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken)
{
    return db.Books.AsNoTracking()
        .SingleOrDefaultAsync(book => book.Id == id, cancellationToken);
}

public Task<Book?> GetForUpdateAsync(
    int id, CancellationToken cancellationToken)
{
    return db.Books.SingleOrDefaultAsync(
        book => book.Id == id, cancellationToken);
}



    public async Task<IReadOnlyList<Book>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await db.Books
            .AsNoTracking()
            .OrderBy(book => book.Id)
            .ToListAsync(cancellationToken);
    }


// EfBookRepository.cs
public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
    RestrictedDelete.ExecuteAsync(
        db.Books.Where(book => book.Id == id),
        "FK_Loans_Books_BookId",
        "This book has loan history.",
        cancellationToken);


 
}