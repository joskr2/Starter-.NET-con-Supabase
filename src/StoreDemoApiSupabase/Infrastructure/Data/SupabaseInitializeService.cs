using StoreDemoApiSupabase.Configuration;
using Supabase;

namespace StoreDemoApiSupabase.Infrastructure.Data;

public class SupabaseInitializeService(ISupabaseClientFactory clientFactory, ILogger<SupabaseInitializeService> logger) : IHostedService
{
    private readonly ISupabaseClientFactory _clientFactory = clientFactory;
    private readonly ILogger<SupabaseInitializeService> _logger = logger;

  public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Initializing Supabase client");
        var client = _clientFactory.GetClient();
        await client.InitializeAsync();
        _logger.LogInformation("Supabase client initialized successfully");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
