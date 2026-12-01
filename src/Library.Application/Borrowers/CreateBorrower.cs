using Library.Domain;

namespace Library.Application.Borrowers;

public sealed record BorrowerResponse(
    int Id, string Name, string Email, string Phone);

public sealed class CreateBorrower(IBorrowerRepository borrowers)
{
    public async Task<BorrowerResponse?> ExecuteAsync(
        string name, string email, string phone,
        CancellationToken cancellationToken)
    {
        var borrower = new Borrower(name, email, phone);

        if (!await borrowers.TryAddAsync(borrower, cancellationToken))
            return null;

        return new BorrowerResponse(
            borrower.Id, borrower.Name, borrower.Email, borrower.Phone);
    }
}