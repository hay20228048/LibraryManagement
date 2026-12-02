using Library.Application.Users;
using Library.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Library.Infrastructure.Data;

public sealed class EfUserRepository(LibraryDbContext db) : IUserRepository
{
    public async Task<bool> TryAddAsync(
        User user, CancellationToken cancellationToken)
    {
        var entry = db.Users.Add(user);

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


    public Task<User?> GetByEmailAsync(
    string email, CancellationToken cancellationToken)
{
    return db.Users.AsNoTracking()
        .SingleOrDefaultAsync(user => user.Email == email, cancellationToken);
}
public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken)
{
    return db.Users.AsNoTracking()
        .SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
}

public Task<User?> GetForUpdateAsync(int id, CancellationToken cancellationToken)
{
    return db.Users.SingleOrDefaultAsync(
        user => user.Id == id, cancellationToken);
}

public async Task<SaveProfileStatus> SaveProfileAsync(
    User user, CancellationToken cancellationToken)
{
    try
    {
        await db.SaveChangesAsync(cancellationToken);
        return SaveProfileStatus.Saved;
    }
    catch (DbUpdateConcurrencyException)
    {
        db.Entry(user).State = EntityState.Detached;
        return SaveProfileStatus.NotFound;
    }
    catch (DbUpdateException ex) when (IsDuplicateEmail(ex))
    {
        db.Entry(user).State = EntityState.Detached;
        return SaveProfileStatus.DuplicateEmail;
    }
}

private static bool IsDuplicateEmail(DbUpdateException exception) =>
    exception.InnerException is PostgresException
    {
        SqlState: PostgresErrorCodes.UniqueViolation,
        ConstraintName: "IX_Users_Email"
    };
}