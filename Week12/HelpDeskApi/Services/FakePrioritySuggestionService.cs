using System;

namespace HelpDeskApi.Services;

public class FakePrioritySuggestionService : IPrioritySuggestionService
{
    public Task<string> SuggestPriorityAsync(string title, string description)
    {
        return Task.FromResult("normal");
    }
}
