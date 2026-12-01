namespace Library.Domain;

public sealed class Loan
{
    public int Id { get; private set; }
    public int BookId { get; private set; }
    public int BorrowerId { get; private set; }
    public DateTimeOffset LoanDate { get; private set; }
    public DateTimeOffset? ReturnDate { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ModifiedAt { get; private set; }

    public Loan(int bookId, int borrowerId, DateTimeOffset loanDate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bookId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(borrowerId);

        BookId = bookId;
        BorrowerId = borrowerId;
        LoanDate = loanDate;
    }

    public void MarkReturned(DateTimeOffset returnDate)
    {
        if (ReturnDate.HasValue)
            return;

        if (returnDate < LoanDate)
            throw new ArgumentOutOfRangeException(
                nameof(returnDate), "A return cannot occur before the loan starts.");

        ReturnDate = returnDate;
        ModifiedAt = returnDate;
    }
}