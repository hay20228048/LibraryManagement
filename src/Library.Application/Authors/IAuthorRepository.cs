using Library.Domain;

namespace Library.Application.Authors;

public interface IAuthorRepository
{
    Task AddAsync(Author author, CancellationToken cancellationToken);
    Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Author>> GetAllAsync(CancellationToken cancellationToken);
    Task<Author?> GetForUpdateAsync(int id, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}



