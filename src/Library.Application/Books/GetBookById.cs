namespace Library.Application.Books;

public sealed class GetBookById(IBookRepository books)
{
    public async Task<BookResponse?> ExecuteAsync(
        int id, CancellationToken cancellationToken)
    {
        var book = await books.GetByIdAsync(id, cancellationToken);

        return book is null
            ? null
            : new BookResponse(
                book.Id, book.Title, book.Isbn, book.PublishedDate, book.AuthorId);
    }
}