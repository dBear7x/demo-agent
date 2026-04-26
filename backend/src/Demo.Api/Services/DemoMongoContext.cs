using Demo.Api.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Demo.Api.Services;

public sealed class DemoMongoContext
{
    public IMongoClient Client { get; }
    public IMongoDatabase Database { get; }
    public IMongoCollection<SignalRecord> Signals { get; }
    public IMongoCollection<DecompositionJob> DecompositionJobs { get; }

    public DemoMongoContext(IOptions<DemoDbSettings> options)
    {
        var s = options.Value;
        Client = new MongoClient(s.ConnectionString);
        Database = Client.GetDatabase(s.DatabaseName);
        Signals = Database.GetCollection<SignalRecord>("signals");
        DecompositionJobs = Database.GetCollection<DecompositionJob>("decompositionJobs");
    }
}
