using MongoDB.Driver;

namespace LibraryService.Infrastructure.Mongo;

/// <summary>
/// Initializes MongoDB database and collections on application startup.
/// </summary>
public sealed class DbInitializer
{
    private readonly MongoContext _mongoContext;

    public DbInitializer(MongoContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task InitializeAsync()
    {
        try
        {
            var database = _mongoContext.GetDatabase();

            // Ensure collections exist
            var collections = await database.ListCollectionNamesAsync();
            var collectionList = await collections.ToListAsync();

            if (!collectionList.Contains("Books"))
            {
                await database.CreateCollectionAsync("Books");
            }

            if (!collectionList.Contains("Members"))
            {
                await database.CreateCollectionAsync("Members");
            }

            if (!collectionList.Contains("LoanRecords"))
            {
                await database.CreateCollectionAsync("LoanRecords");
            }
        }
        catch (MongoCommandException ex) when (ex.Code == 48)
        {
            // Collection already exists, safe to ignore
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to initialize MongoDB database.", ex);
        }
    }
}
