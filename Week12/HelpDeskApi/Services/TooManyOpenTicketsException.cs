using System;

namespace HelpDeskApi.Services;

public class TooManyOpenTicketsException : Exception
{
    public TooManyOpenTicketsException() : base("En fazla 3 açık talep oluşturabilirsiniz.")
    {
        
    }
}
