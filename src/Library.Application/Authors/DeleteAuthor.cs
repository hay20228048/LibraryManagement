namespace Library.Application.Authors;

public sealed class DeleteAuthor(IAuthorRepository authors)
{
    public Task<bool> ExecuteAsync(int id, CancellationToken cancellationToken)
    {
        return authors.DeleteAsync(id, cancellationToken);
    }
}