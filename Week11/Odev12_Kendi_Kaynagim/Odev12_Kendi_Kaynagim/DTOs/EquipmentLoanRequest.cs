using System;
using System.ComponentModel.DataAnnotations;

namespace KendiKaynagim.DTOs;

public record EquipmentLoanRequest
{
    private string _equipmentCode { get; set; } = string.Empty;
    private string? _purpose;

    [Required(ErrorMessage = "Ekipman kodu zorunludur.")]
    [RegularExpression(@"^[A-Z]{3}-[0-9]{3}$",
        ErrorMessage = "Ekipman kodu CAM-001 biçiminde olmalıdır.")]
    public string EquipmentCode
    {
        get => _equipmentCode;
        init => _equipmentCode = value?.Trim().ToUpperInvariant() ?? string.Empty;
    }

    [Required(ErrorMessage = "Ekipman kodu zorunludur.")]
    [StringLength(100, ErrorMessage = "Ekipman adı en fazla 100 karakter olabilir.")]
    public string EquipmentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ödünç alan birim zorunludur.")]
    [StringLength(100, ErrorMessage = "Birim adı en fazla 100 karakter olabilir.")]
    public string BorrowerUnit { get; init; } = string.Empty;

    [Required(ErrorMessage = "Ödünç alma tarihi zorunludur.")]
    public DateOnly? BorrowDate { get; init; }

    [Required(ErrorMessage = "İade tarihi zorunludur.")]
    public DateOnly? ReturnDate { get; init; }

    [Range(1, 5, ErrorMessage = "Ekipman miktarı 1 ile 5 arasında olmalıdır.")]
    public int Quantity { get; init; }

    public string? Purpose
    {
        get => _purpose;
        init => _purpose = string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
