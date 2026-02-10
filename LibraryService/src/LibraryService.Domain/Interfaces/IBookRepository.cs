using LibraryService.Domain.Entities;

namespace LibraryService.Domain.Interfaces;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default);
    Task<string> CreateAsync(Book book, CancellationToken ct = default);
    Task<bool> UpdateAsync(Book book, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}
