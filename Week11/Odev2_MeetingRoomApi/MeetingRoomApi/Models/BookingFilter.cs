using System;
using System.ComponentModel.DataAnnotations;

namespace MeetingRoomApi.Models;

public class BookingFilter
{
    private string? _roomCode;

    [RegularExpression(
        @"^[A-C]-\d{3}$",
        ErrorMessage = "Oda kodu A-101 biçiminde olmalıdır.")]
    public string? RoomCode
    {
        get => _roomCode;
        set => _roomCode = value?.Trim().ToUpperInvariant();
    }

    public DateOnly? BookingDate { get; set; }

    [Range(1, 20, ErrorMessage = "Minimum kişi sayısı 1 ile 20 arasında olmalıdır.")]
    public int? MinAttendees { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Sayfa numarası en az 1 olmalıdır.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Sayfa boyutu 1 ile 50 arasında olmalıdır.")]
    public int PageSize { get; set; } = 10;

    [RegularExpression(
        @"^(date|-date|start|-start)$",
        ErrorMessage = "Sıralama değeri date, -date, start veya -start olmalıdır.")]
    public string? Sort { get; set; } = "date";
}
