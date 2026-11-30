using System;
using System.ComponentModel.DataAnnotations;

namespace MeetingRoomApi.Models;

public class Booking
{
    public int Id { get; set; }

    [MaxLength(5)]
    public string RoomCode { get; set; } = string.Empty;

    [MaxLength(60)]
    public string BookedBy { get; set; } = string.Empty;

    [MaxLength(254)]
    public string ContactEmail { get; set; } = string.Empty;

    public DateOnly BookingDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int AttendeeCount { get; set; }

    [MaxLength(200)]
    public string? Purpose { get; set; }

    [MaxLength(10)]
    public string Channel { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
