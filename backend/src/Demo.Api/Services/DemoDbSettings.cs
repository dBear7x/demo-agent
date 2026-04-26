namespace Demo.Api.Services;

public sealed class DemoDbSettings
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "demo";
}
