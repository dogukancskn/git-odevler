using System;

namespace HelpDeskApi.Services;

public class KeywordPrioritySuggestionService : IPrioritySuggestionService
{
    public Task<string> SuggestPriorityAsync(string title, string description)
    {
        var content = $"{title} {description}".ToLowerInvariant();

        string priority;
        if (content.Contains("acil") ||
            content.Contains("çöktü") ||
            content.Contains("erişilemiyor") ||
            content.Contains("veri kaybı"))
        {
            priority = "high";
        }
        else if( content.Contains("öneri") ||
            content.Contains("isteğim"))
        {
            priority = "low";
        }
        else
        {
            priority = "normal";
        }

        return Task.FromResult(priority);
    }
}
