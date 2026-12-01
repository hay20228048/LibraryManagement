using Library.Domain;

namespace Library.Application.Loans;

public sealed class LoanOperations(ILoanRepository loans, TimeProvider clock)
{
    public async Task<IReadOnlyList<LoanResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var results = await loans.GetAllAsync(cancellationToken);
        return results.Select(ToResponse).ToArray();
    }

    public async Task<LoanResponse?> GetByIdAsync(
        int id, CancellationToken cancellationToken)
    {
        var loan = await loans.GetByIdAsync(id, cancellationToken);
        return loan is null ? null : ToResponse(loan);
    }

    public async Task<LoanResponse?> ReturnAsync(
        int id, CancellationToken cancellationToken)
    {
        var loan = await loans.GetForUpdateAsync(id, cancellationToken);

        if (loan is null)
            return null;

        if (loan.ReturnDate.HasValue)
            return ToResponse(loan);

        var now = clock.GetUtcNow();

        // Match PostgreSQL's timestamp precision before sending the response.
        var returnDate = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));

        loan.MarkReturned(returnDate < loan.LoanDate ? loan.LoanDate : returnDate);

        var savedLoan = await loans.SaveReturnAsync(loan, cancellationToken);
        return savedLoan is null ? null : ToResponse(savedLoan);
    }

    private static LoanResponse ToResponse(Loan loan) =>
        new(loan.Id, loan.BookId, loan.BorrowerId, loan.LoanDate, loan.ReturnDate);
}