using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LibraryService.Domain.Entities;

public sealed class LoanRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    public string BookId { get; set; } = null!;
    public string MemberId { get; set; } = null!;

    public DateTime BorrowedAtUtc { get; set; }
    public DateTime? ReturnedAtUtc { get; set; }
}
