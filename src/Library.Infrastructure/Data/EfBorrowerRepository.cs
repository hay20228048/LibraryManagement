using Library.Application.Borrowers;
using Library.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Library.Infrastructure.Data;

public sealed class EfBorrowerRepository(LibraryDbContext db) : IBorrowerRepository
{
    public async Task<bool> TryAddAsync(
        Borrower borrower, CancellationToken cancellationToken)
    {
        var entry = db.Borrowers.Add(borrower);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (IsDuplicateEmail(ex))  
        {
            entry.State = EntityState.Detached;
            return false;
        }
    }
    public async Task<IReadOnlyList<Borrower>> GetAllAsync(
    CancellationToken cancellationToken)
{
    return await db.Borrowers.AsNoTracking()
        .OrderBy(borrower => borrower.Id)
        .ToListAsync(cancellationToken);
}

public Task<Borrower?> GetByIdAsync(
    int id, CancellationToken cancellationToken)
{
    return db.Borrowers.AsNoTracking()
        .SingleOrDefaultAsync(borrower => borrower.Id == id, cancellationToken);
}

public Task<Borrower?> GetForUpdateAsync(
    int id, CancellationToken cancellationToken)
{
    return db.Borrowers.SingleOrDefaultAsync(
        borrower => borrower.Id == id, cancellationToken);
}

public async Task<BorrowerUpdateStatus> SaveUpdateAsync(
    Borrower borrower, CancellationToken cancellationToken)
{
    try
    {
        await db.SaveChangesAsync(cancellationToken);
        return BorrowerUpdateStatus.Saved;
    }
    catch (DbUpdateConcurrencyException)
    {
        db.Entry(borrower).State = EntityState.Detached;
        return BorrowerUpdateStatus.NotFound;
    }
    catch (DbUpdateException ex) when (IsDuplicateEmail(ex))
    {
        db.Entry(borrower).State = EntityState.Detached;
        return BorrowerUpdateStatus.DuplicateEmail;
    }
}
 
public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
    RestrictedDelete.ExecuteAsync(
        db.Borrowers.Where(borrower => borrower.Id == id),
        "FK_Loans_Borrowers_BorrowerId",
        "This borrower has loan history.",
        cancellationToken);

private static bool IsDuplicateEmail(DbUpdateException exception) =>
    exception.InnerException is PostgresException
    {
        SqlState: PostgresErrorCodes.UniqueViolation,
        ConstraintName: "IX_Borrowers_Email"
    };
}