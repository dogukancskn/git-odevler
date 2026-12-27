using System;
using EquipmentLendingApi.Entities.Enums;
using EquipmentLendingApi.Entities.Identity;

namespace EquipmentLendingApi.Entities;

public class BorrowRecord
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public DateTime BorrowedAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public BorrowStatus Status { get; set; } = BorrowStatus.Active;
}
