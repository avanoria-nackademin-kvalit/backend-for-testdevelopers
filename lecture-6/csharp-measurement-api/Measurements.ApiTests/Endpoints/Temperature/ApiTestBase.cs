using Microsoft.AspNetCore.Mvc.Testing;

namespace Measurements.ApiTests.Endpoints.Temperature;

public abstract class ApiTestBase : IAsyncDisposable
{
    protected const string Endpoint = "/api/measurements/temperature";
    private readonly WebApplicationFactory<Program> _factory;
    protected HttpClient Client { get; }
    protected static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    protected ApiTestBase()
    {
        _factory = new WebApplicationFactory<Program>();
        Client = _factory.CreateClient();
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _factory.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}