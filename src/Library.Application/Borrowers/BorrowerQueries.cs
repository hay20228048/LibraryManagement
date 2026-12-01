using Library.Domain;

namespace Library.Application.Borrowers;

public sealed class BorrowerQueries(IBorrowerRepository borrowers)
{
    public async Task<IReadOnlyList<BorrowerResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var results = await borrowers.GetAllAsync(cancellationToken);
        return results.Select(ToResponse).ToArray();
    }

    public async Task<BorrowerResponse?> GetByIdAsync(
        int id, CancellationToken cancellationToken)
    {
        var borrower = await borrowers.GetByIdAsync(id, cancellationToken);
        return borrower is null ? null : ToResponse(borrower);
    }

    private static BorrowerResponse ToResponse(Borrower borrower) =>
        new(borrower.Id, borrower.Name, borrower.Email, borrower.Phone);
}