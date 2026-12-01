using System;
using System.ComponentModel.DataAnnotations;

namespace MeetingRoomApi.Models;

public sealed record BookingRequest
{
    private string _roomCode = string.Empty;
    private string _bookedBy = string.Empty;
    private string _contactEmail = string.Empty;

    private string? _purpose;


    [Required(ErrorMessage = "Oda kodu zorunludur.")]
    [RegularExpression(@"^[A-C]-\d{3}$",
        ErrorMessage = "Oda kodu A-101 biçiminde olmalıdır (blok A–C, 3 haneli numara)."
    )]
    public string RoomCode
    {
        get => _roomCode;
        init => _roomCode = (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    [Required(ErrorMessage = "Rezervasyonu yapan kişinin adı zorunludur.")]
    [StringLength(60, MinimumLength = 2,
        ErrorMessage = "Rezervasyonu yapan kişinin adı 2–60 karakter olmalıdır."
    )]
    public string BookedBy
    {
        get => _bookedBy;
        init => _bookedBy = (value ?? string.Empty).Trim();
    }

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(254, ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    public string ContactEmail
    {
        get => _contactEmail;
        init => _contactEmail = (value ?? string.Empty).Trim();
    }

    [Required(ErrorMessage = "Rezervasyon tarihi zorunludur.")]
    public DateOnly? BookingDate { get; init; }

    [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
    public TimeOnly? StartTime { get; init; }

    [Required(ErrorMessage = "Bitiş saati zorunludur.")]
    public TimeOnly? EndTime { get; init; }

    [Range(1, 20, ErrorMessage = "Kişi sayısı 1 ile 20 arasında olmalıdır.")]
    public int AttendeeCount { get; init; }

    [StringLength(200, ErrorMessage = "Amaç en fazla 200 karakter olabilir.")]
    public string? Purpose
    {
        get => _purpose;
        init
        {
            var trimmed = value?.Trim();
            _purpose = string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }
    }
}

