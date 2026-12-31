using System;
using Eco.Gameplay.Players;
using Eco.Gameplay.Systems.Chat;
using Eco.Gameplay.Systems.Messaging.Chat.Commands;
using Eco.Shared.Services;

namespace jcdcdev.Eco.Signs.Commands;

[ChatCommandHandler]
public static class SignSuggestionCommand
{
    private const string NewIssueUrl = "https://github.com/jcdcdev/jcdcdev.Eco.Signs/issues/new";
    private const string TemplateName = "sign_suggestion.md";
    private const int MaxTitleLength = 72;

    [ChatSubCommand("Sign", "Opens a prefilled GitHub issue for a sign suggestion.")]
    public static void Suggest(User user, string suggestion = null)
    {
        if (string.IsNullOrWhiteSpace(suggestion))
        {
            user.MsgLocStr("Usage: /sign suggest <what the sign should show or do>");
            return;
        }

        var idea = suggestion.Trim();
        var title = BuildTitle(idea);
        var body = BuildBody(idea, user.Name);
        var url = BuildUrl(title, body);

        user.Player?.ClientRPC("SetClipboardText", url);
        user.OpenWebpage(url);
        user.MsgLocStr("Opened a prefilled GitHub sign suggestion in your browser. The link was also copied to your clipboard.");
    }

    private static string BuildTitle(string idea)
    {
        var firstLine = idea.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
        if (firstLine.Length <= MaxTitleLength)
        {
            return $"[Sign] {firstLine}";
        }

        return $"[Sign] {firstLine[..(MaxTitleLength - 3)].TrimEnd()}...";
    }

    private static string BuildBody(string idea, string userName)
    {
        return $"### Sign idea\n\n{idea}\n\n### Pattern or options\n\n_No response_\n\n### Extra details\n\nSuggested in game by {userName}.\n";
    }

    private static string BuildUrl(string title, string body)
    {
        return $"{NewIssueUrl}?template={TemplateName}&title={Uri.EscapeDataString(title)}&body={Uri.EscapeDataString(body)}";
    }
}
