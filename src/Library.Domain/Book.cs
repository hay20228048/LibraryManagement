namespace Library.Domain;

public sealed class Book
{
    public int Id { get; private set; }
    public string Title { get; private set; }
    public string Isbn { get; private set; }
    public DateOnly PublishedDate { get; private set; }
    public int AuthorId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ModifiedAt { get; private set; }

    public Book(string title, string isbn, DateOnly publishedDate, int authorId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(isbn);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(authorId);

        Title = title.Trim();
        Isbn = isbn.Trim();
        PublishedDate = publishedDate;
        AuthorId = authorId;
    }

    public void UpdateDetails(
    string title, string isbn, DateOnly publishedDate,
    int authorId, DateTimeOffset modifiedAt)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(title);
    ArgumentException.ThrowIfNullOrWhiteSpace(isbn);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(authorId);

    title = title.Trim();
    isbn = isbn.Trim();

    if (Title == title && Isbn == isbn &&
        PublishedDate == publishedDate && AuthorId == authorId)
        return;

    Title = title;
    Isbn = isbn;
    PublishedDate = publishedDate;
    AuthorId = authorId;
    ModifiedAt = modifiedAt;
}
}