using System;

namespace HelpDeskApi.Services;

public class PrioritySuggestionException : Exception
{
    public PrioritySuggestionException() : base("Öncelik öneri servisi şu anda kullanılamıyor.")
    {
    }
}
