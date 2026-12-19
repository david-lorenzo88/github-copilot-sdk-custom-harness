using FinanceClaw.Shared;
using FinanceClaw.Tools;
using Microsoft.Copilot;

namespace FinanceClaw.Steps;

/// <summary>
/// Paso 2 · Herramientas a medida con AIFunctionFactory.
/// get_stock_price skips permission; place_trade goes through Permissions.OnRequest and asks the user.
/// </summary>
public static class Step02_CustomTools
{
    public static T Configure<T>(T config) where T : SessionOptionsBase
    {
        Step01_Hello.Configure(config);

        config.Tools = new SessionToolOptions { Definitions = FinanceTools.All() };
        config.Permissions!.OnRequest = Approvals.TradesOnly;
        return config;
    }

    public static async Task RunAsync()
    {
        await using var client = await ClawClient.StartAsync();
        await using var session = await client.CreateSessionAsync(Configure(new CreateSessionOptions()));

        await ConsoleChat.RunAsync(session, "Paso 2 · Herramientas a medida");
    }
}
