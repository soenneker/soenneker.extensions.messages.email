using System;
using System.Collections.Generic;
using Soenneker.Messages.Email;

namespace Soenneker.Extensions.Messages.Email;

/// <summary>
/// A collection of helpful EmailMessage extension methods
/// </summary>
public static class EmailMessagesExtension
{
    /// <summary>
    /// Converts the properties of an EmailMessage into a dictionary of token strings for use in email templates.
    /// </summary>
    /// <param name="message">The EmailMessage to extract tokens from.</param>
    /// <returns>A dictionary where each key-value pair represents a token and its string value.</returns>
    public static Dictionary<string, string> ToTokenDictionary(this EmailMessage message)
    {
        if (message is null)
            return new Dictionary<string, string>();

        return new Dictionary<string, string>(13, StringComparer.Ordinal)
        {
            ["to"] = CollectionToken(message.To),
            ["cc"] = CollectionToken(message.Cc),
            ["bcc"] = CollectionToken(message.Bcc),
            ["replyTo"] = message.ReplyTo ?? string.Empty,
            ["name"] = message.Name ?? string.Empty,
            ["address"] = message.Address ?? string.Empty,
            ["subject"] = message.Subject ?? string.Empty,
            ["contentFileName"] = message.ContentFileName ?? string.Empty,
            ["templateFileName"] = message.TemplateFileName ?? string.Empty,
            ["format"] = Convert.ToString((object?)message.Format)!,
            ["priority"] = Convert.ToString((object?)message.Priority)!,
            ["tokens"] = CollectionToken(message.Tokens),
            ["partials"] = CollectionToken(message.Partials),
        };
    }

    private static string CollectionToken<T>(T? value) where T : class
    {
        if (value is null)
            return string.Empty;

        return value.GetType() == typeof(T) ? value.ToString()! : Convert.ToString(value)!;
    }
}
