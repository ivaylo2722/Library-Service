using LibraryService.Application.Dtos.Books;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;
using MapsterMapper;

namespace LibraryService.Application.Services;

public sealed class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMapper _mapper;

    public BookService(IBookRepository bookRepository, IMapper mapper)
    {
        _bookRepository = bookRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<BookResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var books = await _bookRepository.GetAllAsync(ct);
        return books.Select(_mapper.Map<BookResponse>).ToList();
    }

    public async Task<BookResponse?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var book = await _bookRepository.GetByIdAsync(id, ct);
        return book is null ? null : _mapper.Map<BookResponse>(book);
    }

    public Task<string> CreateAsync(CreateBookRequest request, CancellationToken ct = default)
    {
        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            PublishedYear = request.PublishedYear,
            IsBorrowed = false,
            BorrowedByMemberId = null
        };

        return _bookRepository.CreateAsync(book, ct);
    }

    public async Task<bool> UpdateAsync(string id, UpdateBookRequest request, CancellationToken ct = default)
    {
        var existing = await _bookRepository.GetByIdAsync(id, ct);
        if (existing is null) return false;

        existing.Title = request.Title;
        existing.Author = request.Author;
        existing.PublishedYear = request.PublishedYear;

        return await _bookRepository.UpdateAsync(existing, ct);
    }

    public Task<bool> DeleteAsync(string id, CancellationToken ct = default) =>
        _bookRepository.DeleteAsync(id, ct);
}
