using Supabase;

namespace StoreDemoApiSupabase.Infrastructure.Data;

public interface ISupabaseClientFactory
{
    Client GetClient();
}

public class SupabaseClientFactory(Client client) : ISupabaseClientFactory
{
    private readonly Client _client = client;

  public Client GetClient() => _client;
}
