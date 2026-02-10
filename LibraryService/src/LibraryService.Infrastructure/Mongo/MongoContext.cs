using LibraryService.Infrastructure.Options;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LibraryService.Infrastructure.Mongo;

/// <summary>
/// Demonstrates IConfiguration -> IOptionsMonitor pattern.
/// </summary>
public sealed class MongoContext
{
    private readonly IOptionsMonitor<MongoSettings> _options;

    public MongoContext(IOptionsMonitor<MongoSettings> options)
    {
        _options = options;
    }

    public IMongoDatabase GetDatabase()
    {
        var settings = _options.CurrentValue;
        var client = new MongoClient(settings.ConnectionString);
        return client.GetDatabase(settings.DatabaseName);
    }
}
