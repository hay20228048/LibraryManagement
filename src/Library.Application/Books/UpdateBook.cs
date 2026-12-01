namespace Library.Application.Books;

public sealed class UpdateBook(IBookRepository books)
{
    public async Task<(SaveBookStatus Status, BookResponse? Book)> ExecuteAsync(
        int id, string title, string isbn, DateOnly publishedDate,
        int authorId, CancellationToken cancellationToken)
    {
        var book = await books.GetForUpdateAsync(id, cancellationToken);

        if (book is null)
            return (SaveBookStatus.BookNotFound, null);

        book.UpdateDetails(title, isbn, publishedDate, authorId, DateTimeOffset.UtcNow);

        var status = await books.SaveAsync(cancellationToken);

        if (status != SaveBookStatus.Saved)
            return (status, null);

        return (status, new BookResponse(
            book.Id, book.Title, book.Isbn, book.PublishedDate, book.AuthorId));
    }
}