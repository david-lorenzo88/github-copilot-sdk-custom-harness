using FinanceClaw.Shared;
using Microsoft.Copilot;

namespace FinanceClaw.Steps;

/// <summary>
/// Paso 3 · Tu cartera en ficheros.
/// Copilot's built-in tools (read, edit, shell…) work on workspace/, under two layers of control:
///  - Permissions.OnRequest: may this tool run? (reads inside the repo, writes inside workspace/, shell asks)
///  - Hooks: policy and audit around every call (portfolio.csv is read-only, audit.log, trade confirmations)
/// </summary>
public static class Step03_FilesPermissionsHooks
{
    public static T Configure<T>(T config) where T : SessionOptionsBase
    {
        Step02_CustomTools.Configure(config);

        config.WorkingDirectory = Paths.Workspace;
        config.Permissions!.OnRequest = Approvals.Portfolio;
        config.Hooks = new SessionHookOptions { Handlers = AuditHooks.Create() };
        return config;
    }

    public static async Task RunAsync()
    {
        await using var client = await ClawClient.StartAsync();
        await using var session = await client.CreateSessionAsync(Configure(new CreateSessionOptions()));

        await ConsoleChat.RunAsync(session, "Paso 3 · Cartera en ficheros, permisos y hooks");
    }
}
