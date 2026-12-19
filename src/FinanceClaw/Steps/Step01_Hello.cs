using FinanceClaw.Shared;
using Microsoft.Copilot;

namespace FinanceClaw.Steps;

/// <summary>
/// Paso 1 · Hola, motor de Copilot.
/// A CopilotClient starts the bundled runtime; a session is one agentic conversation.
/// </summary>
public static class Step01_Hello
{
    public static T Configure<T>(T config) where T : SessionOptionsBase
    {
        config.Model = ClawClient.Model;
        config.WorkingDirectory = Paths.Workspace;
        // The app brings its own config: don't pick up the presenter's personal Copilot settings and plugins.
        config.EnableConfigDiscovery = false;
        // v2 groups session options by concern: Events, Tools, Permissions, Hooks, Skills, Agents, Mcp, State…
        config.Events = new SessionEventOptions { Streaming = true };
        config.SystemMessage = new SystemMessageConfig
        {
            Mode = SystemMessageMode.Append,
            Content = ClawClient.Instructions,
        };
        config.Permissions = new SessionPermissionOptions { OnRequest = Approvals.DenyAll };
        return config;
    }

    public static async Task RunAsync()
    {
        await using var client = await ClawClient.StartAsync();
        await using var session = await client.CreateSessionAsync(Configure(new CreateSessionOptions()));

        await ConsoleChat.RunAsync(session, "Paso 1 · Hola Copilot SDK");
    }
}
