using Library.Domain;

namespace Library.Application.Books;

public enum SaveBookStatus
{
    Saved,
    DuplicateIsbn,
    AuthorNotFound,
    BookNotFound
}
public interface IBookRepository
{

    Task<SaveBookStatus> AddAsync(Book book, CancellationToken cancellationToken);    
    Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken);
    Task<Book?> GetForUpdateAsync(int id, CancellationToken cancellationToken);
    Task<SaveBookStatus> SaveAsync(CancellationToken cancellationToken);   
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}