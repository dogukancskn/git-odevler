namespace MeetingRoomApi.Models;

public record class BookingPagedResponse
(
    int Page, int PageSize, int TotalCount, List<BookingResponse> Items
)
{

}
