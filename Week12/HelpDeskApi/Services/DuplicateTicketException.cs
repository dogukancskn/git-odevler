using System;

namespace HelpDeskApi.Services;

public class DuplicateTicketException : Exception
{
    public DuplicateTicketException() : base(
        "Aynı başlıkta açık bir talebiniz zaten bulunmaktadır."
    )
    {

    }
}
