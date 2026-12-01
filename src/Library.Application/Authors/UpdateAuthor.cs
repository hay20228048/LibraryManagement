namespace Library.Application.Authors;

public sealed class UpdateAuthor(IAuthorRepository authors)
{
    public async Task<AuthorResponse?> ExecuteAsync(
        int id,
        string name,
        string? bio,
        CancellationToken cancellationToken)
    {
        var author = await authors.GetForUpdateAsync(id, cancellationToken);

        if (author is null)
            return null;

        author.UpdateDetails(name, bio, DateTimeOffset.UtcNow);
        await authors.SaveChangesAsync(cancellationToken);

        return new AuthorResponse(author.Id, author.Name, author.Bio);
    }
}