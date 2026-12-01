using System;

namespace MeetingRoomApi.Models;

public sealed record BookingResponse(
     int Id,
    string RoomCode,
    string BookedBy,
    string ContactEmail,
    DateOnly BookingDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int AttendeeCount,
    string? Purpose,
    string Channel,
    DateTime CreatedAt
)
{
    public static BookingResponse From(Booking booking)
    {
        return new BookingResponse(
            booking.Id,
            booking.RoomCode,
            booking.BookedBy,
            booking.ContactEmail,
            booking.BookingDate,
            booking.StartTime,
            booking.EndTime,
            booking.AttendeeCount,
            booking.Purpose,
            booking.Channel,
            booking.CreatedAt
        );
    }
}
