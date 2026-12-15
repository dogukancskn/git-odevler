using System;

namespace HelpDeskApi.Services;

public class FailingPrioritySuggestionService : IPrioritySuggestionService
{
    public Task<string> SuggestPriorityAsync(string title, string description)
    {
        throw new PrioritySuggestionException();
    }
}
