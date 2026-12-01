using Library.Domain;

namespace Library.Application.Loans;

public sealed record LoanResponse(
    int Id, int BookId, int BorrowerId,
    DateTimeOffset LoanDate, DateTimeOffset? ReturnDate);

public sealed class BorrowBook(ILoanRepository loans, TimeProvider clock)
{
    public async Task<(CreateLoanStatus Status, LoanResponse? Loan)> ExecuteAsync(
        int bookId, int borrowerId, CancellationToken cancellationToken)
    {
        var loan = new Loan(bookId, borrowerId, clock.GetUtcNow());
        var status = await loans.AddAsync(loan, cancellationToken);

        if (status != CreateLoanStatus.Created)
            return (status, null);

        return (status, new LoanResponse(
            loan.Id, loan.BookId, loan.BorrowerId, loan.LoanDate, loan.ReturnDate));
    }
}