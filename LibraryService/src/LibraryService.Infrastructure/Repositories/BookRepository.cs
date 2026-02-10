// NOTE: repositories are thin data-access layer (DL) components.
using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;
using LibraryService.Infrastructure.Mongo;
using MongoDB.Driver;

namespace LibraryService.Infrastructure.Repositories;

public sealed class BookRepository : IBookRepository
{
    private readonly IMongoCollection<Book> _collection;

    public BookRepository(MongoContext context)
    {
        _collection = context.GetDatabase().GetCollection<Book>("Books");
    }

    public async Task<Book?> GetByIdAsync(string id, CancellationToken ct = default) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default) =>
        await _collection.Find(_ => true).ToListAsync(ct);

    public async Task<string> CreateAsync(Book book, CancellationToken ct = default)
    {
        await _collection.InsertOneAsync(book, cancellationToken: ct);
        return book.Id;
    }

    public async Task<bool> UpdateAsync(Book book, CancellationToken ct = default)
    {
        var result = await _collection.ReplaceOneAsync(x => x.Id == book.Id, book, cancellationToken: ct);
        return result.ModifiedCount == 1;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id, ct);
        return result.DeletedCount == 1;
    }
}
