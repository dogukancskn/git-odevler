using System;

namespace KendiKaynagim.Models;

public class EquipmentLoan
{
    public int Id { get; set; }

    public string EquipmentCode { get; set; } = string.Empty;

    public string EquipmentName { get; set; } = string.Empty;

    public string BorrowerUnit { get; set; } = string.Empty;

    public DateOnly BorrowDate { get; set; }

    public DateOnly ReturnDate { get; set; }

    public int Quantity { get; set; }

    public string? Purpose { get; set; }

    public string LoanChannel { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public bool IsReturned { get; set; } = false;
}
