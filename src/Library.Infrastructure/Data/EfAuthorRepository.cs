using Library.Application.Authors;
using Library.Domain;
using Microsoft.EntityFrameworkCore;
namespace Library.Infrastructure.Data;

public sealed class EfAuthorRepository(LibraryDbContext db)
    : IAuthorRepository
{
    public async Task AddAsync(Author author, CancellationToken cancellationToken)
    {
        db.Authors.Add(author);
        await db.SaveChangesAsync(cancellationToken);
    }


    public Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken)
{
    
    return db.Authors.AsNoTracking()
        .SingleOrDefaultAsync(author => author.Id == id, cancellationToken);
}

public async Task<IReadOnlyList<Author>> GetAllAsync(
    CancellationToken cancellationToken)
{
    return await db.Authors
        .AsNoTracking()
        .OrderBy(author => author.Id)
        .ToListAsync(cancellationToken);
}
public Task<Author?> GetForUpdateAsync(
    int id, CancellationToken cancellationToken)
{
    return db.Authors
        .SingleOrDefaultAsync(author => author.Id == id, cancellationToken);
}

public async Task SaveChangesAsync(CancellationToken cancellationToken)
{
    await db.SaveChangesAsync(cancellationToken);
}


 
public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
    RestrictedDelete.ExecuteAsync(
        db.Authors.Where(author => author.Id == id),
        "FK_Books_Authors_AuthorId",
        "This author still has books.",
        cancellationToken);


}