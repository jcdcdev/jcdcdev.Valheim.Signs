using System;
using System.Collections.Generic;
using System.Linq;
using Jotunn.Entities;
using UnityEngine;
using Logger = Jotunn.Logger;

namespace jcdcdev.Valheim.Signs.Commands;

public class SuggestSignCommand : ConsoleCommand
{
    private const string SignRequestUrl = "https://github.com/jcdcdev/jcdcdev.Valheim.Signs/issues/new";
    private const int MaxMessageLength = 1500;

    public override string Name => "suggest";

    public override string Help => "Open a pre-filled sign request on GitHub: /suggest <what should the sign show?>";

    public override void Run(string[] args, Terminal context)
    {
        var message = string.Join(" ", args).Trim();
        if (message.Length == 0)
        {
            Reply(context, "Usage: /suggest <what should the sign show?>");
            Reply(context, "Example: /suggest a sign showing the time until the nearest boss altar can be used");
            return;
        }

        if (message.Length > MaxMessageLength)
        {
            message = message.Substring(0, MaxMessageLength).Trim();
        }

        var name = message;
        var display = message;
        var separator = message.IndexOf(':');
        if (separator > 0 && separator < message.Length - 1)
        {
            name = message.Substring(0, separator).Trim();
            display = message.Substring(separator + 1).Trim();
        }

        var query = new Dictionary<string, string>
        {
            ["template"] = "sign_request.yml",
            ["title"] = $"Sign request: {Shorten(name, 72)}",
            ["sign-name"] = Shorten(name, 80),
            ["display"] = display,
            ["details"] = $"Requested in game from jcdcdev.Valheim.Signs v{VersionInfo.Version}."
        };
        var url = SignRequestUrl + "?" + string.Join("&",
            query.Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));

        try
        {
            Application.OpenURL(url);
            Reply(context, "Opening a pre-filled sign request in your browser.");
            Reply(context, "Review the form and submit it on GitHub.");
        }
        catch (Exception ex)
        {
            Logger.LogWarning($"Failed to open sign request URL: {ex.Message}");
            Reply(context, "Could not open your browser. Visit https://github.com/jcdcdev/jcdcdev.Valheim.Signs/issues/new?template=sign_request.yml");
        }
    }

    private static void Reply(Terminal? context, string message)
    {
        var text = $"[Signs] {message}";
        if (context != null)
        {
            context.AddString(text);
            return;
        }

        Logger.LogInfo(text);
    }

    private static string Shorten(string value, int maxLength)
    {
        if (value.Length <= maxLength)
        {
            return value;
        }

        return value.Substring(0, maxLength - 3).TrimEnd() + "...";
    }
}
