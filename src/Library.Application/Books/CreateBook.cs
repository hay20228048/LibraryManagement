using Library.Domain;

namespace Library.Application.Books;

public sealed record BookResponse(
    int Id, string Title, string Isbn, DateOnly PublishedDate, int AuthorId);

public sealed class CreateBook(IBookRepository books)
{
    public async Task<(SaveBookStatus Status, BookResponse? Book)> ExecuteAsync(
        string title,
        string isbn,
        DateOnly publishedDate,
        int authorId,
        CancellationToken cancellationToken)
    {
        var book = new Book(title, isbn, publishedDate, authorId);
        var status = await books.AddAsync(book, cancellationToken);

        if (status != SaveBookStatus.Saved)
            return (status, null);

        return (status, new BookResponse(
            book.Id, book.Title, book.Isbn, book.PublishedDate, book.AuthorId));
    }
}