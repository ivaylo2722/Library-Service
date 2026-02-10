using LibraryService.Application.Dtos.Books;

namespace LibraryService.Application.Interfaces;

public interface IBookService
{
    Task<IReadOnlyList<BookResponse>> GetAllAsync(CancellationToken ct = default);
    Task<BookResponse?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<string> CreateAsync(CreateBookRequest request, CancellationToken ct = default);
    Task<bool> UpdateAsync(string id, UpdateBookRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}
