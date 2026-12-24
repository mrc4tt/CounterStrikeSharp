using System.Reflection;
using CounterStrikeSharp.API.Modules.Utils;

namespace CounterStrikeSharp.API.Core.Translations;

public static class StringExtensions
{
    // "{Name}" for every ChatColors field, in declaration order (the order the tags are replaced
    // in). The fields are mutable, so the value is read when a tag is found, not cached here.
    private static readonly (string Pattern, System.Reflection.FieldInfo Field)[] ColorTags =
        typeof(ChatColors).GetFields().Select(field => ($"{{{field.Name}}}", field)).ToArray();

    public static string ReplaceColorTags(this string message)
    {
        // Runs for every localized string. Most have no tag at all, and the reflection over
        // ChatColors plus one pattern string per field used to be redone on each call.
        if (!message.Contains('{'))
        {
            return message;
        }

        var modifiedValue = message;
        foreach (var (pattern, field) in ColorTags)
        {
            if (modifiedValue.Contains(pattern, StringComparison.OrdinalIgnoreCase))
            {
                modifiedValue = modifiedValue.Replace(pattern, field.GetValue(null)?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
            }
        }

        return modifiedValue.Equals(message) ? message : $" {modifiedValue}";
    }
}
