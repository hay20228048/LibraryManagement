using Library.Application.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Library.Infrastructure.Data;

internal static class RestrictedDelete
{
    public static async Task<bool> ExecuteAsync<TEntity>(
        IQueryable<TEntity> query,
        string constraintName,
        string message,
        CancellationToken cancellationToken)
        where TEntity : class
    {
        try
        {
            return await query.ExecuteDeleteAsync(cancellationToken) > 0;
        }
        catch (PostgresException ex) when (
            ex.SqlState == PostgresErrorCodes.ForeignKeyViolation &&
            ex.ConstraintName == constraintName)
        {
            throw new ResourceInUseException(message, ex);
        }
    }
}