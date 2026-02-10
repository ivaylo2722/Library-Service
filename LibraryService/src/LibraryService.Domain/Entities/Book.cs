using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LibraryService.Domain.Entities;

public sealed class Book
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public int PublishedYear { get; set; }

    public bool IsBorrowed { get; set; }
    public string? BorrowedByMemberId { get; set; }
}
