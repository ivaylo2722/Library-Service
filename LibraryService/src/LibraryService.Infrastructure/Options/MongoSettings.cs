namespace LibraryService.Infrastructure.Options;

public sealed class MongoSettings
{
    public const string SectionName = "DB";

    public string ConnectionString { get; init; } ="mongodb+srv://ivailoterziev9_db_user:ivo987654321@db.l7v90ii.mongodb.net/?appName=DB";
    public string DatabaseName { get; init; } = "LibraryDb";
}
