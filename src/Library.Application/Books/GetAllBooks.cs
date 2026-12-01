namespace Library.Application.Books;

public sealed class GetAllBooks(IBookRepository books)
{
    public async Task<IReadOnlyList<BookResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var results = await books.GetAllAsync(cancellationToken);

        return results.Select(book => new BookResponse(
            book.Id, book.Title, book.Isbn, book.PublishedDate, book.AuthorId))
            .ToList();
    }
}