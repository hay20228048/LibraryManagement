namespace Library.Application.Books;

public sealed class DeleteBook(IBookRepository books)
{
    public Task<bool> ExecuteAsync(int id, CancellationToken cancellationToken)
    {
        return books.DeleteAsync(id, cancellationToken);
    }
}