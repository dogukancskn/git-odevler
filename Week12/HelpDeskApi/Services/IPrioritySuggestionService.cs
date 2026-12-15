using System;

namespace HelpDeskApi.Services;

public interface IPrioritySuggestionService
{
    Task<string> SuggestPriorityAsync(string title, string description);
}
