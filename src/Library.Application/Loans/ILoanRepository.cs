using Library.Domain;

namespace Library.Application.Loans;

public enum CreateLoanStatus
{
    Created,
    BookUnavailable,
    BookNotFound,
    BorrowerNotFound
}

public interface ILoanRepository
{
    Task<CreateLoanStatus> AddAsync(Loan loan, CancellationToken cancellationToken);
    Task<IReadOnlyList<Loan>> GetAllAsync(CancellationToken cancellationToken);
    Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Loan?> GetForUpdateAsync(int id, CancellationToken cancellationToken);
    Task<Loan?> SaveReturnAsync(Loan loan, CancellationToken cancellationToken);
}