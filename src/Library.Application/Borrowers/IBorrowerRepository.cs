using Library.Domain;

namespace Library.Application.Borrowers;

public enum BorrowerUpdateStatus
{
    Saved,
    NotFound,
    DuplicateEmail
}

public interface IBorrowerRepository
{
    Task<bool> TryAddAsync(Borrower borrower, CancellationToken cancellationToken);
    Task<IReadOnlyList<Borrower>> GetAllAsync(CancellationToken cancellationToken);
    Task<Borrower?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Borrower?> GetForUpdateAsync(int id, CancellationToken cancellationToken);

    Task<BorrowerUpdateStatus> SaveUpdateAsync(
    Borrower borrower, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}