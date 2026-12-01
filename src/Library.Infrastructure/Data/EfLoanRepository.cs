using Library.Application.Loans;
using Library.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Library.Infrastructure.Data;

public sealed class EfLoanRepository(LibraryDbContext db) : ILoanRepository
{
    public async Task<CreateLoanStatus> AddAsync(
        Loan loan, CancellationToken cancellationToken)
    {
        var entry = db.Loans.Add(loan);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return CreateLoanStatus.Created;
        }
        catch (DbUpdateException ex) when (GetFailure(ex) is CreateLoanStatus failure)
        {
            entry.State = EntityState.Detached;
            return failure;
        }
    }

    private static CreateLoanStatus? GetFailure(DbUpdateException exception) =>
        exception.InnerException switch
        {
            PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_Loans_ActiveBook"
            } => CreateLoanStatus.BookUnavailable,

            PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation,
                ConstraintName: "FK_Loans_Books_BookId"
            } => CreateLoanStatus.BookNotFound,

            PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation,
                ConstraintName: "FK_Loans_Borrowers_BorrowerId"
            } => CreateLoanStatus.BorrowerNotFound,

            _ => null
        };

public async Task<IReadOnlyList<Loan>> GetAllAsync(
    CancellationToken cancellationToken)
{
    return await db.Loans.AsNoTracking()
        .OrderBy(loan => loan.Id)
        .ToListAsync(cancellationToken);
}

public Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken)
{
    return db.Loans.AsNoTracking()
        .SingleOrDefaultAsync(loan => loan.Id == id, cancellationToken);
}

public Task<Loan?> GetForUpdateAsync(int id, CancellationToken cancellationToken)
{
    return db.Loans.SingleOrDefaultAsync(
        loan => loan.Id == id, cancellationToken);
}

public async Task<Loan?> SaveReturnAsync(
    Loan loan, CancellationToken cancellationToken)
{
    try
    {
        await db.SaveChangesAsync(cancellationToken);
        return loan;
    }
    catch (DbUpdateConcurrencyException)
    {
        db.Entry(loan).State = EntityState.Detached;
        return await GetByIdAsync(loan.Id, cancellationToken);
    }
}
}