namespace Library.Application.Borrowers;

public sealed class BorrowerCommands(IBorrowerRepository borrowers)
{
    public async Task<(BorrowerUpdateStatus Status, BorrowerResponse? Borrower)>
        UpdateAsync(
            int id, string name, string email, string phone,
            CancellationToken cancellationToken)
    {
        var borrower = await borrowers.GetForUpdateAsync(id, cancellationToken);

        if (borrower is null)
            return (BorrowerUpdateStatus.NotFound, null);

        borrower.UpdateDetails(name, email, phone, DateTimeOffset.UtcNow);
        var status = await borrowers.SaveUpdateAsync(borrower, cancellationToken);

        if (status != BorrowerUpdateStatus.Saved)
            return (status, null);

        return (status, new BorrowerResponse(
            borrower.Id, borrower.Name, borrower.Email, borrower.Phone));
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        return borrowers.DeleteAsync(id, cancellationToken);
    }
}